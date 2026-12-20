using System.Windows;
using My_PortA.Repository;
using My_PortA.Services;
using My_PortA.ViewModel;

namespace My_PortA.View
{
    public partial class LoginView : Window
    {
        // Gemmer ViewModel som håndterer login-logikken
        private readonly LoginViewModel _loginViewModel;

        private readonly ProductViewModel _productViewModel;
        private IProductRepository _productRepository;
        private ISaleRepository _saleRepository;
        private SaleViewModel _saleViewModel;

        private UserViewModel _userViewModel;
        private readonly IMessage _msg;

        // Constructor modtager LoginViewModel.
        public LoginView(LoginViewModel loginViewModel, IProductRepository productRepository,IMessage msg,SaleViewModel sale,ISaleRepository saleRepo,ProductViewModel productViewModel,UserViewModel userViewModel)
        {
            InitializeComponent();

            _productRepository = productRepository;
            _productViewModel = productViewModel;
            _msg = msg;

            // Gemmer ViewModel så vinduet kan bruge den
            _loginViewModel = loginViewModel;

            // Gør ViewModel til DataContext for vinduet
            DataContext = _loginViewModel;

            // Lytter efter succesfuldt login
            _loginViewModel.LoginSucceeded += LoginViewModel_LoginSucceeded;

            _saleViewModel = sale;
            _saleRepository = saleRepo;
            _userViewModel = userViewModel;
        }

        // Åbner MainWindow efter succesfuldt login
        private void LoginViewModel_LoginSucceeded()
        {
            MainWindow mainWindow = new MainWindow( _loginViewModel.LoginInstance,  _productRepository,_msg, _saleViewModel,_saleRepository, _productViewModel, _loginViewModel,_userViewModel);

            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
            Close();
        }


        //overfører adgangskoden fra PasswordBox til ViewModel
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _loginViewModel.Password = PasswordBox.Password;
        }
    }
}