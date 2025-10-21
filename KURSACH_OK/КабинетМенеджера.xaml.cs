using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace KURSACH_OK
{
    /// <summary>
    /// Логика взаимодействия для КабинетМенеджера.xaml
    /// </summary>
    public partial class КабинетМенеджера : Window
    {
        kursachokEntities BD = new kursachokEntities();

        public КабинетМенеджера()
        {
            InitializeComponent();

            showdatagriduslugi();
            showdatagridzapisi();

            // Настройка ComboBox для статусов
            var statusList = BD.Статус.ToList();
            statuscb.ItemsSource = statusList;
            statuscb.DisplayMemberPath = "Наименование";
            statuscb.SelectedValuePath = "Код_статуса";
            statuscb.SelectedIndex = 0;

            // Настройка ComboBox для категорий (исправлено: используем categoryList)
            var categoryList = BD.Категория.ToList();
            categrycb.ItemsSource = categoryList;
            categrycb.DisplayMemberPath = "Наименование";
            categrycb.SelectedValuePath = "Код_категории";
            categrycb.SelectedIndex = 0;
        }

        // Класс для отображения записей в DataGrid
        public class DataRow
        {
            public string ClientName { get; set; }
            public string ServiceName { get; set; }
            public string StatusName { get; set; }
            public DateTime dataivremya { get; set; }

            public int OrderId { get; set; }
            public int ServiceId { get; set; }
            public int StatusId { get; set; }
        }

        // Отображение записей (состав заказов) в zapisdg
        private void showdatagridzapisi()
        {
            var list = new List<DataRow>();

            var compositions = BD.Состав_заказа
                .Where(x => x.Статус_услуги == 1 || x.Статус_услуги == 2)
                .ToList();

            foreach (var comp in compositions)
            {
                var order = BD.Заказ.FirstOrDefault(o => o.Код_заказа == comp.Код_заказа);
                DateTime date = (DateTime)order.Дата_и_время;

                var client = order != null
                    ? BD.Пользователь.FirstOrDefault(p => p.Код_пользователя == order.Код_пользователя)
                    : null;
                var service = BD.Услуги.FirstOrDefault(u => u.Код_услуги == comp.Код_услуги);
                var status = BD.Статус.FirstOrDefault(s => s.Код_статуса == comp.Статус_услуги);

                string clientName = client != null
                    ? $"{client.Имя} {client.Фамилия}"
                    : "Неизвестный клиент";

                list.Add(new DataRow
                {
                    ClientName = clientName,
                    ServiceName = service?.Наименование ?? "Неизвестная услуга",
                    StatusName = status?.Наименование ?? "Неизвестный статус",
                    dataivremya = date,
                    OrderId = comp.Код_заказа ?? 0,
                    ServiceId = comp.Код_услуги ?? 0,
                    StatusId = comp.Статус_услуги ?? 0
                });
            }

            zapisdg.ItemsSource = list;
        }

        // Отображение списка услуг в uslugadg
        private void showdatagriduslugi()
        {
            uslugadg.ItemsSource = BD.Услуги.ToList();
        }

        // Обновление статуса через кнопку "Сохранить статус"
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (zapisdg.SelectedItem is DataRow row)
            {
                var comp = BD.Состав_заказа
                    .FirstOrDefault(x =>
                        x.Код_заказа == row.OrderId &&
                        x.Код_услуги == row.ServiceId);

                if (comp != null)
                {
                    comp.Статус_услуги = Convert.ToInt32(statuscb.SelectedValue);
                    BD.SaveChanges();
                    showdatagridzapisi();
                }
                else
                {
                    MessageBox.Show(
                        "Не удалось найти запись в базе данных.",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show(
                    "Выберите запись для редактирования.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // Редактирование услуги
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (uslugadg.SelectedItem is Услуги svc)
            {
                if (!string.IsNullOrWhiteSpace(nametb.Text))
                    svc.Наименование = nametb.Text;

                if (!string.IsNullOrWhiteSpace(opistb.Text))
                    svc.Описание = opistb.Text;

                if (decimal.TryParse(pricetb.Text, out var price))
                    svc.Стоимость = price;

                if (TimeSpan.TryParse(largetb.Text, out var dur))
                    svc.Продолжительность = dur;

                // Берём выбранную категорию из ComboBox.SelectedValue
                if (categrycb.SelectedValue is int catId)
                    svc.Код_категории = catId;

                BD.SaveChanges();
                showdatagriduslugi();
            }
        }

        // Добавление новой услуги
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                                        "Добавить услугу?",
                                        "Добавление услуги",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Information);
            if (result == MessageBoxResult.Yes)
            {
                if (decimal.TryParse(pricetb.Text, out var price) &&
                TimeSpan.TryParse(largetb.Text, out var dur) &&
                categrycb.SelectedValue is int catId)
                {
                    var svc = new Услуги
                    {
                        Наименование = nametb.Text,
                        Описание = opistb.Text,
                        Стоимость = price,
                        Продолжительность = dur,
                        Код_категории = catId
                    };
                    BD.Услуги.Add(svc);
                    BD.SaveChanges();
                    showdatagriduslugi();
                }
            }           
        }

        // При выборе услуги в таблице — заполняем поля для редактирования
        private void uslugadg_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (uslugadg.SelectedItem is Услуги svc)
            {
                nametb.Text = svc.Наименование;
                opistb.Text = svc.Описание;
                pricetb.Text = svc.Стоимость?.ToString() ?? "";
                largetb.Text = svc.Продолжительность?.ToString() ?? "";

                // Устанавливаем выбранную категорию
                categrycb.SelectedValue = svc.Код_категории;
            }
        }

        // Альтернативный способ обновить статус (если у вас в дизайне ещё одна кнопка)
        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Button_Click(sender, e);
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            new АвторизацияРегистрация().Show();
            this.Close();
        }
    }
}
