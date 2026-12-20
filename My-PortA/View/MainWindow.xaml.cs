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
using My_PortA.Repository;
using My_PortA.Services;


namespace My_PortA
{
    public partial class MainWindow : Window
    {
        private ProductViewModel productViewModel;

        private SaleViewModel SaleViewModel;

        private IProductRepository productRepository;

        private IMessage _msg;

        private ISaleRepository _sale;

        private UserViewModel UserViewModel;

        private readonly LoginViewModel _loginViewModel;


        private readonly Login _login;
        public string CurrentUserInfo => $"{_login.CurrentUsername} - {_login.CurrentUserRole}";

        public MainWindow(Login login, IProductRepository repo, IMessage msg, SaleViewModel saleViewModel, ISaleRepository sale, ProductViewModel pro, LoginViewModel loginViewModel, UserViewModel userViewModel)
        {
            InitializeComponent();

            _login = login;
            _loginViewModel = loginViewModel;
            this._msg = msg;
            DataContext = this;
            _msg = msg;
            _sale = sale;
            productRepository = repo;
            productViewModel = pro;
            SaleViewModel = saleViewModel;
            UserViewModel = userViewModel;
        }

        // Skjuler Mainframe og viser hovedmenuens knapper igen
        public void VisHovedMenu()
        {
            MainFrame.Content = null; // Rydder den nuværende side
            MainFrame.Visibility = Visibility.Collapsed;
            HomePageGrid.Visibility = Visibility.Visible;
        }

        //Skjuler hovedmneu og åbner brugeradministration i Mainframe
        private void Brugeradministration_Click(object sender, RoutedEventArgs e)
        {
            if (!_login.IsCurrentUserAdmin())
            {
                _msg.ShowError("Du har ikke adgang til brugeradministration.");
                return;
            }
            HomePageGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new My_PortA.View.UserAdministrationPage(UserViewModel,_msg));
        }

        private void Produktoversigt_Click(object sender, RoutedEventArgs e)
        {
            HomePageGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;

            MainFrame.Navigate(new ProductPage(productViewModel));
        }

    
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            HomePageGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;

            MainFrame.Navigate(new SalePage(productViewModel, _msg, _sale, SaleViewModel, this));
        }
        private void LogUd_Click(object sender, RoutedEventArgs e)
        {
            Logout();
        }


    

    private void Logout()
        {
            MessageBoxResult result = MessageBox.Show("Er du sikker på, at du vil logge ud?", "Bekræft log ud", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _login.Logout();

                LoginView loginView = new LoginView(_loginViewModel, productRepository, _msg, SaleViewModel, _sale, productViewModel,UserViewModel);  
                Application.Current.MainWindow = loginView;
                loginView.Show();
                Close();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            HomePageGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;

            MainFrame.Navigate(new UserAdministrationPage(UserViewModel,_msg));
        }
    }
}
        