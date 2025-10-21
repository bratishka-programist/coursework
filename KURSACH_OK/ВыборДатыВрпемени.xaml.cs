using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity; // Для DbFunctions
using Word = Microsoft.Office.Interop.Word;

namespace KURSACH_OK
{
    /// <summary>
    /// Логика взаимодействия для ВыборДатыВрпемени.xaml
    /// </summary>
    public partial class ВыборДатыВрпемени : Window
    {
        kursachokEntities BD = new kursachokEntities();

        List<Услуги> услуги = new List<Услуги>();
        DateTime dateTime;
        int id;
        decimal totalcost;
        TimeSpan result;

        public ВыборДатыВрпемени(List<Услуги> услугиs, int id, decimal totalcost)
        {
            InitializeComponent();
            this.id = id;
            this.totalcost = totalcost;
            услуги = услугиs;

            var data = BD.Мастер.ToList();
            master.ItemsSource = data;
            master.DisplayMemberPath = "Имя";
            master.SelectedValuePath = "Код_мастера";
            master.SelectedIndex = 0;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            // 1) Выбор мастера
            if (master.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, выберите мастера.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2) Выбор даты и времени
            if (!datePicker.SelectedDate.HasValue || timeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, выберите дату и время.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime selectedDate = datePicker.SelectedDate.Value;
            if (selectedDate.Date < DateTime.Today)
            {
                MessageBox.Show("Нельзя выбрать дату раньше сегодняшнего дня.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            

            string timeString = (timeComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (timeString == null || !TimeSpan.TryParse(timeString, out TimeSpan selectedTime))
            {
                MessageBox.Show("Некорректный формат времени.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DateTime selectedDateTime = selectedDate.Date + selectedTime;
            if (selectedDateTime < DateTime.Now)
            {
                MessageBox.Show(
                    "Нельзя выбрать время раньше текущего момента.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }
            dateTime = selectedDate.Date + selectedTime;
            DateTime startTime = dateTime;

            // 3) Считаем суммарную длительность выбранных услуг
            TimeSpan totalDuration = TimeSpan.Zero;
            foreach (var u in услуги)
                if (u.Продолжительность.HasValue)
                    totalDuration += u.Продолжительность.Value;

            DateTime endTime = startTime + totalDuration;
            int masterId = (int)master.SelectedValue;
            DateTime day = startTime.Date;

            // 4) Получаем все заказы мастера на этот день
            var existingOrders = BD.Заказ
                .Where(z => z.Код_мастера == masterId
                         && DbFunctions.TruncateTime(z.Дата_и_время) == day)
                .ToList();

            // 5) Проверяем перекрытие интервалов
            foreach (var ord in existingOrders)
            {
                // Выгружаем в память все Duration
                var durations = BD.Состав_заказа
                    .Where(c => c.Код_заказа == ord.Код_заказа
                             && c.Услуги.Продолжительность.HasValue)
                    .Select(c => c.Услуги.Продолжительность.Value)
                    .ToList();

                TimeSpan ordDuration = durations
                    .Aggregate(TimeSpan.Zero, (sum, next) => sum + next);

                DateTime ordStart = (DateTime)ord.Дата_и_время;
                DateTime ordEnd = ordStart + ordDuration;

                // Если интервалы пересекаются
                if (startTime < ordEnd && ordStart < endTime)
                {
                    MessageBox.Show(
                        $"Мастер уже занят с {ordStart:HH:mm} до {ordEnd:HH:mm}. " +
                        "Пожалуйста, выберите другое время.",
                        "Невозможно записаться",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }

            // 6) Сохраняем новый заказ
            var заказ = new Заказ
            {
                Код_пользователя = id,
                Общая_стоимость_заказа = totalcost,
                Дата_и_время = startTime,
                Код_мастера = masterId
            };
            BD.Заказ.Add(заказ);
            BD.SaveChanges();

            // 7) Сохраняем состав заказа
            foreach (var усл in услуги)
            {
                BD.Состав_заказа.Add(new Состав_заказа
                {
                    Код_заказа = заказ.Код_заказа,
                    Код_услуги = усл.Код_услуги,
                    Статус_услуги = 1
                });
            }
            BD.SaveChanges();
            ////ЧЕК ОБ ОПЛАТЕ
            try
            {
                var wordApp = new Word.Application();
                wordApp.Visible = false; // Скрываем Word для более быстрой работы
                var wordDoc = wordApp.Documents.Add();

                // Настраиваем форматирование
                var firstword = wordDoc.Paragraphs.Add();
                firstword.Range.Text = "ИП Барбершоп 'Бритва'\n";
                firstword.Range.Font.Size = 16;
                firstword.Range.Font.Bold = 1;
                firstword.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;

                var title = wordDoc.Paragraphs.Add();
                title.Range.Text = "Чек об оплате\n";
                title.Range.Font.Size = 16;
                title.Range.Font.Bold = 1;
                title.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;

                // Добавляем информацию о заказе
                var content = wordDoc.Paragraphs.Add();
                content.Range.Font.Size = 12;
                content.Range.Font.Bold = 0;
                content.Range.Text = $"Номер заказа: {заказ.Код_заказа}\n" +
                                     $"Дата и время: {dateTime:dd.MM.yyyy HH:mm}\n" +
                                     $"Мастер: {(master.SelectedItem as Мастер)?.Имя}\n" +
                                     $"Клиент: {BD.Пользователь.FirstOrDefault(p => p.Код_пользователя == id)?.Имя}\n\n";

                // Добавляем таблицу с услугами
                var table = wordDoc.Tables.Add(content.Range, услуги.Count + 1, 3);
                table.Borders.Enable = 1; // Включаем границы таблицы
                table.Rows[1].Cells[1].Range.Text = "Услуга";
                table.Rows[1].Cells[2].Range.Text = "Продолжительность";
                table.Rows[1].Cells[3].Range.Text = "Стоимость (руб.)";
                table.Rows[1].Range.Font.Bold = 1;

                int row = 2;
                foreach (var услуга in услуги)
                {
                    table.Rows[row].Cells[1].Range.Text = услуга.Наименование;
                    table.Rows[row].Cells[2].Range.Text = услуга.Продолжительность?.ToString(@"hh\:mm\:ss") ?? "-";
                    table.Rows[row].Cells[3].Range.Text = услуга.Стоимость?.ToString("F2") ?? "0.00";
                    row++;
                }

                // Добавляем итоговую стоимость
                var total = wordDoc.Paragraphs.Add();
                total.Range.Text = $"\nИтого: {totalcost:F2} руб.";
                total.Range.Font.Bold = 1;

                // Сохраняем документ
                string projectFolder = AppDomain.CurrentDomain.BaseDirectory;
string fileName = $@"{projectFolder}Чек_заказ_{заказ.Код_заказа}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
                wordDoc.SaveAs2(fileName);
                wordDoc.Close();
                wordApp.Quit();

                MessageBox.Show($"Чек сохранён: {fileName}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании чека: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            ////


            MessageBox.Show(
                $"Запись создана: {startTime:dd.MM.yyyy HH:mm}–{endTime:HH:mm}, сумма: {totalcost:C} руб.",
                "Успех",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            this.Close();
        }
    }
}
