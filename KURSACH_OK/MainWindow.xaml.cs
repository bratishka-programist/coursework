using System.Windows;

namespace KURSACH_OK
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        //вход в систему
        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            СписокУслуг списокУслуг = new СписокУслуг(0);
            списокУслуг.Show();
            this.Close();
        }
    }
}