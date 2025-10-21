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
using System.Xml.Linq;
using Mail_LIB;

namespace KURSACH_OK
{
    public partial class АвторизацияРегистрация : Window
    {

        kursachokEntities BD = new kursachokEntities();

        public АвторизацияРегистрация()
        {
            InitializeComponent();
        }
        
        private void vhod_Click(object sender, RoutedEventArgs e)
        {
            string log = login.Text;
            string pas = paroltext.Text;

            Mail_LIB.ClassLIB classLIB = new ClassLIB();

            // Проверка логина
            var loginCheck = classLIB.check_login(log);
            if (!loginCheck.isValid)
            {
                MessageBox.Show(loginCheck.message);
                return;
            }

            // Проверка пароля
            var passwordCheck = classLIB.check_password(pas);
            if (!passwordCheck.isValid)
            {
                MessageBox.Show(passwordCheck.message);
                return;
            }

            // Если логин и пароль прошли проверку, продолжаем
            var access_rights = BD.Права_доступа.FirstOrDefault(x => x.Логин == log);
            if (access_rights == null)
            {
                MessageBox.Show("Не правильный логин!");
                return;
            }
            if (access_rights.Пароль != pas)
            {
                MessageBox.Show("Неуспешная авторизация!");        
                return;
            }

            var user = BD.Пользователь.FirstOrDefault(x => x.Логин == log);

            if (user.Код_роли == 1)
            {
                СписокУслуг услуги = new СписокУслуг(user.Код_пользователя);
                услуги.Show();
                this.Close();
            }
            if (user.Код_роли == 2)
            {
                КабинетМенеджера кабинет = new КабинетМенеджера();
                кабинет.Show();
                this.Close();
            }
            if (user.Код_роли == 3)
            {
                КабинетАдмина кабинет = new КабинетАдмина();
                кабинет.Show();
                this.Close();
            }
        }

        //реализация просмотра пароля
        private void parolavto_PasswordChanged(object sender, RoutedEventArgs e)
        {
            paroltext.Text = parolavto.Password;
        }
        private void Button_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            parolavto.Visibility = Visibility.Hidden;
        }
        private void Button_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            parolavto.Visibility = Visibility.Visible;
        }

        private void vhoduslugi_Click(object sender, RoutedEventArgs e)
        {
            СписокУслуг списокУслуг = new СписокУслуг(0);
            списокУслуг.Show();
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Mail_LIB.ClassLIB classLIB = new ClassLIB();
            string fio1 = fio.Text;
            string login = txtlogin.Text;
            string password = pas1.Password;
            string password1 = pas2.Password;


            if (password != password1)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }
            // Проверка логина
            var loginCheck = classLIB.check_login(login);
            if (!loginCheck.isValid)
            {
                MessageBox.Show(loginCheck.message);
                return;
            }
            // Проверка пароля
            var passwordCheck = classLIB.check_password(password);
            if (!passwordCheck.isValid)
            {
                MessageBox.Show(passwordCheck.message);
                return;
            }

            Права_доступа права = new Права_доступа
            {
                Логин = login,
                Пароль = password,
            };
            BD.Права_доступа.Add(права);
            BD.SaveChanges();

            string[] nameParts = fio1.Split(' ');

            string lastName = nameParts[0];   // Фамилия (Иванов)
            string firstName = nameParts[1];  // Имя (Иван)
            string middleName = nameParts[2];

            Пользователь пользователь = new Пользователь
            {
                Фамилия = lastName,
                Имя = firstName,
                Отчество = middleName,
                Логин = login,
                Код_роли = 1
            };
            BD.Пользователь.Add(пользователь);
            BD.SaveChanges();
            MessageBox.Show("Вы успешно зарегестрировались!");

            fio.Text = "";
            txtlogin.Text = "";
            pas1.Password = "";
            pas2.Password = "";
        }
    }
}
