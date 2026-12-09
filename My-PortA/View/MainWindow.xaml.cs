using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using My_PortA.ViewModel;
using My_PortA.View;
using My_PortA.Model;


namespace My_PortA
{
    public partial class MainWindow : Window
    {
        private ProductViewModel productViewModel;

        private readonly Login _login;
        public string CurrentUserInfo => $"{_login.CurrentUsername} - {_login.CurrentUserRole}";

        public MainWindow(Login login)
        {
            InitializeComponent();

            _login = login;
            DataContext = this;

            productViewModel = new ProductViewModel();
        }

        // Skjuler Mainframe og viser hovedmenuens knapper igen
        public void VisHovedMenu()
        {
            MainFrame.Visibility = Visibility.Collapsed;
            HomePageGrid.Visibility = Visibility.Visible;
        }

        //Skjuler hovedmneu og åbner brugeradministration i Mainframe
        private void Brugeradministration_Click(object sender, RoutedEventArgs e)
        {
            if (!_login.IsCurrentUserAdmin())
            {
                MessageBox.Show("Du har ikke adgang til brugeradministration.");
                return;
            }
            HomePageGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new My_PortA.View.UserAdministrationPage());
        }

        private void Produktoversigt_Click(object sender, RoutedEventArgs e)
        {
            HomePageGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;

            MainFrame.Navigate(new ProductPage(productViewModel));
        }

        private void AdministrerProdukt_Click(object sender, RoutedEventArgs e)
        {
            HomePageGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;

            MainFrame.Navigate(new ProductAdministrationPage(productViewModel));
        }



    }
}