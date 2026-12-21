using My_PortA.Model;

using My_PortA.Repository;
using My_PortA.Services;
using My_PortA.View;
using My_PortA.ViewModel;
using System.Windows;
using System.Windows.Controls;

namespace My_PortA
{
    public partial class App : Application
    {
        // Connection string bruges til at oprette forbindelse
        // til vores Azure SQL-database.
        private const string ConnectionString =
            "Server=tcp:gruppe6.database.windows.net,1433;" +
            "Initial Catalog=MyportA;" +
            "Encrypt=True;" +
            "TrustServerCertificate=False;" +
            "Connection Timeout=30;" +
            "Authentication=\"Active Directory Default\";";

        // Denne metode bliver automatisk kaldt når programmet starter. Det er her vi håndtere depenecy injection -RL 
        // det er også her vi skal istansisere alle vores viewmodels, så alle viewmodel bruger samme instans -RL
        protected override void OnStartup(StartupEventArgs e)
        {

            base.OnStartup(e);


            

            // Repositories
            IUserRepository userRepository = new UserRepository();
            IProductRepository productRepository = new ProductRepository();
            ISaleRepository saleRepository = new SaleRepository();

            // Load from Database
           


            // Services
            IMessage message = new Messages();

            // Login
            Login login = new Login(userRepository);

            // ViewModels
            ProductViewModel productViewModel = new ProductViewModel(productRepository,message);

            LoginViewModel loginViewModel = new LoginViewModel(login,message);

            SaleViewModel saleViewModel = new SaleViewModel(productViewModel,message,saleRepository,productRepository);

            UserViewModel userViewModel = new UserViewModel(userRepository,message);

           
            // View
            LoginView loginView = new LoginView(loginViewModel,productRepository,message,saleViewModel,saleRepository, productViewModel,userViewModel);

            MainWindow = loginView;
            loginView.Show();
        }
    }
}