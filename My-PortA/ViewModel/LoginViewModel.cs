using My_PortA.Model;
using System.ComponentModel;
using System.Windows.Input;

namespace My_PortA.ViewModel
{
    // ViewModel håndterer kommunikationen mellem LoginView og Login klassen.
    public class LoginViewModel : INotifyPropertyChanged
    {
        // Login klassen står for at kontrollere brugerens login.
        private readonly Login _login;

        // Gemmer det brugernavn, som brugeren indtaster.
        private string _username = "";

        public string Username
        {
            get { return _username; }
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        // Indeholder en fejlbesked, hvis login mislykkes.
        private string _errorMessage = "";

        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }

        // Kommandoen bruges til at starte login fra brugergrænsefladen.
        public ICommand LoginCommand { get; }

        // Event bruges til at opdatere brugergrænsefladen,
        // når en property ændres.
        public event PropertyChangedEventHandler? PropertyChanged;

        // Constructor modtager Login klassen.
        public LoginViewModel(Login login)
        {
            _login = login;
        }

        // Metode der håndterer selve loginforsøget.
        public async Task Login(string password)
        {
            // Nulstiller tidligere fejlbeskeder.
            ErrorMessage = "";

            // Kontrollerer brugernavn og adgangskode.
            bool loginSuccessful = await _login.AuthenticateUser(
                Username,
                password);

            // Hvis login mislykkes, vises en fejlbesked.
            if (!loginSuccessful)
            {
                ErrorMessage = "Forkert brugernavn eller adgangskode.";
            }
        }

        // Giver besked om, at en property er blevet ændret.
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
