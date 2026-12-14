using My_PortA.Model;
using System.Windows.Input;

namespace My_PortA.ViewModel
{
    
    public class LoginViewModel : NotifyPropertyChanged
    {
        // Login klassen står for at kontrollere brugerens login.
        private readonly Login _login;

        public Login LoginInstance => _login;

        // Gemmer indtastet brugernavn
        private string _username = "";

        public string Username
        {
            get { return _username; }
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }

        private string _password = "";
        public string Password
        {
            get { return _password; }
            set
            {
                _password = value; OnPropertyChanged(nameof(Password));
            }
        }

        // fejlbesked hvis login mislykkedes
        private string _errorMessage = "";

        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                _errorMessage = value; OnPropertyChanged(nameof(ErrorMessage));

            }
        }

        // kommando for at starte login fra UI
        public ICommand LoginCommand { get; }

        public event Action? LoginSucceeded;
        

        // Constructor modtager Login klassen.
        public LoginViewModel(Login login)
        {
            _login = login;

            LoginCommand = new RelayCommand(async parameter => await LoginUser());
        }

        // 
        private async Task LoginUser()
        {
            // Nulstiller tidligere fejlbeskeder.
            ErrorMessage = "";

            // Kontrollerer brugernavn og adgangskode.
            bool loginSuccessful = await _login.AuthenticateUser(Username, Password);
                

            // Hvis login mislykkes, vises en fejlbesked.
            if (!loginSuccessful)
            {
                ErrorMessage = "Forkert brugernavn eller adgangskode.";
            }
            else
            {
                LoginSucceeded?.Invoke();
            }
        }

        
    }
}
