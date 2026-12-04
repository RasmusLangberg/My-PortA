
using My_PortA.Repository;
using My_PortA.View;
using System.Windows;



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

        // Denne metode bliver kaldt når programmet starter.
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

           


            // Opretter loginvinduet.
            LoginView loginView = new LoginView();

            // Angiver loginvinduet som programmets hovedvindue.
            MainWindow = loginView;

            // Viser loginvinduet på skærmen.
            loginView.Show();
        }

    }
}