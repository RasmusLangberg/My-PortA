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

        private  IProductRepository _productRepository;

        private ISaleRepository _saleRepository;

        
        private SaleViewModel _saleViewModel;

        private readonly IMessage _msg;

        // Constructor modtager LoginViewModel.
        public LoginView(LoginViewModel loginViewModel, IProductRepository productRepository, IMessage msg, SaleViewModel sale, ISaleRepository saleRepo, ProductViewModel productViewModel)
        {
            InitializeComponent();

            _productRepository = productRepository;

            _productViewModel = productViewModel; 

            _msg = msg;

            // Gemmer ViewModel så vinduet kan bruge den
            _loginViewModel = loginViewModel;

            // Gør ViewModel til DataContext for vinduet
            DataContext = _loginViewModel;

            _saleViewModel = sale;
            
            _saleRepository = saleRepo;
        }

        // Metode der bliver kaldt når brugeren trykker på Log ind
        private async void LogInButton_Click(object sender, RoutedEventArgs e)
        {
            // Henter brugernavnet fra tekstfeltet.
            _loginViewModel.Username = UsernameTextBox.Text;

            // Henter adgangskoden fra PasswordBox.
            string password = PasswordBox.Password;

            // Kalder ViewModel og afventer resultatet af loginforsøget
            await _loginViewModel.Login(password);

            // Hvis der er en fejlbesked, vises den i login-vinduet.
            if (!string.IsNullOrEmpty(_loginViewModel.ErrorMessage))
            {
                ErrorTextBlock.Text = _loginViewModel.ErrorMessage;
                ErrorTextBlock.Visibility = Visibility.Visible;
            }
            else
            {
                ErrorTextBlock.Visibility = Visibility.Collapsed;

                // Åbner hovedvinduet efter succesfuldt login
                MainWindow mainWindow = new MainWindow(_loginViewModel.LoginInstance, _productRepository,_msg, _saleViewModel, _saleRepository, _productViewModel);
                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();

                // Lukker login-vinduet
                Close();
            }
        }
    }
}