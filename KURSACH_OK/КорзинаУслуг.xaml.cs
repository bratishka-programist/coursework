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
    /// Логика взаимодействия для КорзинаУслуг.xaml
    /// </summary>
    public partial class КорзинаУслуг : Window
    {
        List<Услуги> услуги = new List<Услуги> ();
        int id;
        decimal totalCost;
        TimeSpan time ;
        TimeSpan oneHour = TimeSpan.FromHours(1.0);


        public КорзинаУслуг(List<Услуги> услугиs, int id)
        {
            InitializeComponent();
            услуги = услугиs;
            this.id = id;
            showdatagrid();
        }

        public void showdatagrid() 
        {
            uslugadg.ItemsSource = null;
            uslugadg.ItemsSource = услуги;
            totalCost = 0;
            foreach (var услуга in услуги)
            {
                if (услуга.Стоимость.HasValue)
                {
                    totalCost += услуга.Стоимость.Value;
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (uslugadg.Items.Count == 0) 
            {
                MessageBox.Show("В корзине нет услуг", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);

                return;
            }
            bool hasDuplicates = услуги
            .GroupBy(u => u.Код_услуги)
            .Any(g => g.Count() > 1);

            if (hasDuplicates)
            {
                MessageBox.Show("В корзине содержатся дублирующиеся услуги", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            foreach (var услуга in услуги)
            {
                if (услуга.Продолжительность.HasValue)
                {
                    time += услуга.Продолжительность.Value;
                }
            }
            //if (time > oneHour) 
            //{
            //    MessageBox.Show("Услуги не должны быть больше 1 часа по продолжительности", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            //    return;
            //}
            
            ВыборДатыВрпемени выбор = new ВыборДатыВрпемени(услуги, id, totalCost);
            выбор.ShowDialog();
            услуги = null;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var data = uslugadg.SelectedValue;
            if (data == null) { return; }
            услуги.Remove((Услуги)data);
            showdatagrid();
        }
    }
}
// переподключить базу
