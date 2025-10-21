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
    /// Логика взаимодействия для ЛичныйКабинет.xaml
    /// </summary>
    public partial class ЛичныйКабинет : Window
    {
        kursachokEntities BD = new kursachokEntities();
        int id;
        List<data> list = new List<data>();
        public ЛичныйКабинет(int id)
        {      
            InitializeComponent();
            this.id = id;
            var data = BD.Пользователь.FirstOrDefault(x => x.Код_пользователя == id);
            FIO.Text = data.Фамилия.ToString() + " " + data.Имя.ToString();
            getdata();
            showdata();
        }

        public class data 
        {
            public string imyauslugi { get; set; }

            public string statususlugi { get; set; }

            public DateTime dataivremya { get; set; }
        }

        public List<data> getdata()
        {
            

            // Получаем все заказы пользователя
            var orders = BD.Заказ.Where(x => x.Код_пользователя == id).ToList();
            
            if (!orders.Any())
            {
                // Если заказов нет, возвращаем пустой список
                return list;
            }

            // Для каждого заказа получаем состав
            foreach (var order in orders)
            {
                var datasostav = BD.Состав_заказа
                    .Where(x => x.Код_заказа == order.Код_заказа)
                    .ToList();
                

                foreach (var sostav in datasostav)
                {
                    // Получаем связанную услугу и статус
                    var usluga = BD.Услуги.FirstOrDefault(u => u.Код_услуги == sostav.Код_услуги);
                    var status = BD.Статус.FirstOrDefault(s => s.Код_статуса == sostav.Статус_услуги);
                    DateTime date = (DateTime)order.Дата_и_время;
                    // Создаем объект data и добавляем его в список
                    list.Add(new data
                    {
                        imyauslugi = usluga?.Наименование ?? "Неизвестная услуга",
                        statususlugi = status?.Наименование ?? "Неизвестный статус",
                        dataivremya = date
                    });
                }
            }

            return list;
        }

        public void showdata()
        {
            uslugiGrid.ItemsSource = list;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            new СписокУслуг(id).Show();
            this.Close();
        }
    }
}
