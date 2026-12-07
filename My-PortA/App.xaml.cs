using System.Windows;
using My_PortA.Model;
using My_PortA.Repository;
using My_PortA.View;
using My_PortA.ViewModel;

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

        // Denne metode bliver automatisk kaldt når programmet starter.
        protected override void OnStartup(StartupEventArgs e)
        {
       
            base.OnStartup(e);

            


            IUserRepository userRepository =
                new UserRepository(ConnectionString);

            Login login = new Login(userRepository);

           
            LoginViewModel loginViewModel =
                new LoginViewModel(login);

           
            LoginView loginView = new LoginView(loginViewModel);

            // Angiver login-vinduet som programmets hovedvindue.
            MainWindow = loginView;

            // Viser login-vinduet.
            loginView.Show();
        }
    }
}