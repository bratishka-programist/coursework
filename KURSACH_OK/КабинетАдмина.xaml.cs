using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace KURSACH_OK
{
    /// <summary>
    /// Логика взаимодействия для КабинетАдмина.xaml
    /// </summary>
    public partial class КабинетАдмина : Window
    {
        kursachokEntities BD = new kursachokEntities();

        public КабинетАдмина()
        {
            InitializeComponent();

            var data = BD.Статус.ToList();
            statuscb.ItemsSource = data;
            statuscb.DisplayMemberPath = "Наименование";
            statuscb.SelectedValuePath = "Код_статуса";
            statuscb.SelectedIndex = 0;

            showdatagridzapisi();
            showusers();
            showmasters();
        }
        public class data
        {
            public string ClientName { get; set; } // Имя и фамилия клиента
            public string ServiceName { get; set; } // Наименование услуги
            public string StatusName { get; set; } // Статус услуги

            public DateTime dataivremya { get; set; }

            public int OrderId { get; set; } // Код заказа (для идентификации)
            public int ServiceId { get; set; } // Код услуги (для идентификации)
            public int StatusId { get; set; } // Код статуса (для идентификации)
        }
        //редактировать статус
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (zapisdg.SelectedItem is data selectedData)
            {
                // Находим запись в таблице Состав_заказа по кодам заказа и услуги
                var composition = BD.Состав_заказа
                    .FirstOrDefault(x => x.Код_заказа == selectedData.OrderId && x.Код_услуги == selectedData.ServiceId);

                if (composition != null)
                {
                    // Обновляем статус услуги, используя значение из ComboBox
                    composition.Статус_услуги = Convert.ToInt32(statuscb.SelectedValue);
                    BD.SaveChanges(); // Сохраняем изменения в базе данных
                    showdatagridzapisi(); // Обновляем DataGrid
                }
                else
                {
                    MessageBox.Show("Не удалось найти запись в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void showdatagridzapisi()
        {
            var list = new List<data>();

            // Получаем состав заказов с фильтром по статусам (1 или 2)
            var compositions = BD.Состав_заказа.ToList();

            foreach (var composition in compositions)
            {
                // Получаем связанный заказ
                var order = BD.Заказ.FirstOrDefault(o => o.Код_заказа == composition.Код_заказа);
                DateTime date = (DateTime)order.Дата_и_время;

                // Получаем клиента из заказа
                var client = order != null ? BD.Пользователь.FirstOrDefault(p => p.Код_пользователя == order.Код_пользователя) : null;
                // Получаем услугу
                var service = BD.Услуги.FirstOrDefault(u => u.Код_услуги == composition.Код_услуги);
                // Получаем статус
                var status = BD.Статус.FirstOrDefault(s => s.Код_статуса == composition.Статус_услуги);

                // Формируем полное имя клиента
                string clientName = client != null ? $"{client.Имя} {client.Фамилия}" : "Неизвестный клиент";

                // Добавляем данные в список
                list.Add(new data
                {
                    ClientName = clientName,
                    ServiceName = service?.Наименование ?? "Неизвестная услуга",
                    StatusName = status?.Наименование ?? "Неизвестный статус",
                    dataivremya = date,

                    OrderId = composition.Код_заказа ?? 0,
                    ServiceId = composition.Код_услуги ?? 0,
                    StatusId = composition.Статус_услуги ?? 0
                });
            }

            // Привязываем список к DataGrid
            zapisdg.ItemsSource = list;
        }
        private void showusers()
        {
            var data = BD.Пользователь.Where(x => x.Код_роли != 3).ToList();
            UsersDG.ItemsSource = data;
        }
        private void showmasters()
        {
            var data = BD.Мастер.ToList();
            MasterDG.ItemsSource = data;
        }

        private void UsersDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (UsersDG.SelectedItem is Пользователь data)
            {
                name.Text = data.Имя;
                lastname.Text = data.Фамилия;
                midllename.Text = data.Отчество;             
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (UsersDG.SelectedItem is Пользователь data)
            {
                if (!string.IsNullOrWhiteSpace(name.Text))
                {
                    data.Имя = name.Text;
                }
                if (!string.IsNullOrWhiteSpace(lastname.Text))
                {
                    data.Фамилия = lastname.Text;
                }
                if (!string.IsNullOrWhiteSpace(midllename.Text))
                {
                    data.Отчество = midllename.Text;
                }
                
                // Сохраняем изменения
                BD.SaveChanges();
                showusers();
            }
        }

        private void uslugadg_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (MasterDG.SelectedItem is Мастер data)
            {
                if (!string.IsNullOrWhiteSpace(name1.Text))
                {
                    data.Имя = name1.Text;
                }
                if (!string.IsNullOrWhiteSpace(lastname1.Text))
                {
                    data.Фамилия = lastname1.Text;
                }
                if (!string.IsNullOrWhiteSpace(midllename1.Text))
                {
                    data.Отчество = midllename1.Text;
                }

                // Сохраняем изменения
                BD.SaveChanges();
                showmasters();
            }
        }

        private void MasterDG_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            if (MasterDG.SelectedItem is Мастер data)
            {
                name1.Text = data.Имя;
                lastname1.Text = data.Фамилия;
                midllename1.Text = data.Отчество;
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            new АвторизацияРегистрация().Show();
            this.Close();
        }
    }
}
