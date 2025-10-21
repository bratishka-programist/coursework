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
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace KURSACH_OK
{
    /// <summary>
    /// Логика взаимодействия для СписокУслуг.xaml
    /// </summary>
    public partial class СписокУслуг : Window
    {
        kursachokEntities BD = new kursachokEntities();
        string cat;
        int ID;
        List<Услуги> услуги = new List<Услуги>();
        public СписокУслуг(int id)
        {
            InitializeComponent();
            var data = BD.Категория.ToList();
            categorycb.ItemsSource = data;
            categorycb.DisplayMemberPath = "Наименование";
            categorycb.SelectedValuePath = "Код_категории";
            categorycb.SelectedIndex = 0;
            ID = id;
            showdatagrid();
            showFIO();
            if (ID == 0)
            {
                addkor.Visibility = Visibility.Hidden;
                showkor.Visibility = Visibility.Hidden;
            }
            else 
            {
                addkor.Visibility = Visibility.Visible;
                showkor.Visibility = Visibility.Visible;
            }
        }
        
        private void MYCABINET_Click(object sender, RoutedEventArgs e)
        {
            if (ID == 0)
            {
                MessageBoxResult result = MessageBox.Show(
                                        "Хотите авторизироваться?",
                                        "Вы не авторизованны в системе",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Information);
                if (result == MessageBoxResult.Yes)
                {
                    АвторизацияРегистрация авторизацияРегистрация = new АвторизацияРегистрация();
                    авторизацияРегистрация.Show();
                    this.Close();
                }
            }
            if (ID != 0)
            {             
                    ЛичныйКабинет кабинет = new ЛичныйКабинет(ID);
                    кабинет.Show();
                    this.Close();
            }
            
        }

        private void showFIO()
        {
            if (ID == 0)
            {
                FIOLABEL.Text = "Незарегестрированный пользователь";

            }
            if (ID != 0)
            {
                var userdata = BD.Пользователь.FirstOrDefault(x => x.Код_пользователя == ID);
                FIOLABEL.Text = userdata.Фамилия.ToString() + " " + userdata.Имя.ToString();
            }

            
        }
        private void showdatagrid() 
        {
            
            var data = BD.Услуги.Where(x => x.Код_категории == (int)categorycb.SelectedValue).ToList();
            uslugadg.ItemsSource = data;
        }

        private void categorycb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var data = BD.Услуги.Where(x => x.Код_категории == (int)categorycb.SelectedValue).ToList();
            uslugadg.ItemsSource = data;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            //ВыборДатыВрпемени выбор = new ВыборДатыВрпемени();
            //выбор.ShowDialog();
        }

        public void uslugadg_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //List <Услуги>
            //MessageBox.Show(uslugadg.);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (uslugadg.SelectedValue == null) { return; }
            var data = (Услуги)uslugadg.SelectedValue;
            услуги.Add(data);
        }

        private void basket(object sender, RoutedEventArgs e)
        {
            КорзинаУслуг корзина = new КорзинаУслуг(услуги, ID);
            корзина.ShowDialog();
        }
    }
}
