using System.Collections.ObjectModel;
using My_PortA.Model;
using My_PortA.Repository;
using My_PortA.Services;

namespace My_PortA.ViewModel;

public class UserViewModel : NotifyPropertyChanged
{
    
    //Interfaces
    private readonly IUserRepository _userRepository;
    private readonly IMessage _message;

    public RelayCommand UpdateUserCommand { get; }


    //lists
    public ObservableCollection<User> Users { get; } = new ObservableCollection<User>();
    


    //Properties
    private User? _selectedUser;
    public User? SelectedUser      // Forbundet til tabellens SelectedItem via bindingen SelectedUser.
    {
        get { return _selectedUser; }
        set
        {
            _selectedUser = value;
            OnPropertyChanged(nameof(SelectedUser));
        }
    }
    //event som bruges af View til at reagere på om en bruger er blevet opdateret 
    public event Action? UpdateSucceeded;
    private UserRole _selectedRole;
    public UserRole SelectedRole
    {
        get { return _selectedRole; }
        set
        {
            _selectedRole = value;
            OnPropertyChanged(nameof(SelectedRole));
        }
    }

    private string _password = "";
    public string Password
    {
        get { return _password; }
        set
        {
           if(value.Length > 100)
            {
                _message.ShowError("max 100 tegn Password");
                return;
            }
            
            
            _password = value;
            OnPropertyChanged(nameof(Password));
        }
    }

    private string _repeatPassword = "";
    public string RepeatPassword
    {
        get { return _repeatPassword; }
        set
        {
            _repeatPassword = value;
            OnPropertyChanged(nameof(RepeatPassword));
        }
    }



    // Konstruktør
    // Modtager repository og beskedservice.
    public UserViewModel(IUserRepository userRepository, IMessage message)
    {
        _userRepository = userRepository;
        _message = message;
        //kobler opdateringskommando til updateuser metoden
        UpdateUserCommand = new RelayCommand(async (parameter) =>{ bool opdateret = await UpdateUser(Password, RepeatPassword);});
    }





    // Henter brugerne og opdaterer listen.
    public async Task<bool> LoadUsers()
    {
        try
        {
            List<User> users = await _userRepository.ReadAll();

            Users.Clear();

            foreach (User user in users)
            {
                Users.Add(user);
            }

            return true;
        }
        catch (Exception)
        {
            _message.ShowError("Kunne ikke hente brugerlisten. Prøv igen.");
            return false;
        }
    }



    // Opretter en ny bruger og sender oplysningerne til repository.
    public async Task<bool> CreateUser(string username, string firstName, string lastName, UserRole role, string password, string repeatPassword)
    {


        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(password))
        {
            _message.ShowError("Alle felter skal udfyldes.");
            return false;
        }

        // Kontrollerer, at de to adgangskoder er ens.
        if (password != repeatPassword)
        {
            _message.ShowError("Adgangskoderne er ikke ens.");
            return false;
        }

        if (username.Length > 100 || firstName.Length > 100 || lastName.Length > 100)
        {
            _message.ShowError("max 100 tegn");
        }


        try
        {
            User user = new User(username.Trim(), firstName.Trim(), lastName.Trim(), role, password);

            await _userRepository.CreateUser(user);

            _message.ShowInfo("Brugeren er oprettet.");
            return true;
        }
        catch (ArgumentException ex)
        {
            _message.ShowError(ex.Message);
            return false;
        }
        catch (Exception)
        {
            _message.ShowError("Brugeren kunne ikke oprettes. Prøv igen.");
            return false;
        }
    }




    // Sletter den valgte bruger og henter listen igen.
    public async Task DeleteUser()
    {
        if (SelectedUser == null)
        {
            _message.ShowError("Vælg en bruger, der skal slettes.");
            return;
        }

        try
        {
            await _userRepository.DeleteUser(SelectedUser.UserId);
        }
        catch (Exception ex)
        {
            _message.ShowError("Kunne ikke slette brugeren: " + ex.Message);
            return;
        }

        SelectedUser = null;

        _message.ShowInfo("Brugeren er slettet.");

        // Henter listen igen. LoadUsers håndterer eventuelle fejl.
        await LoadUsers();
    }


    // Kontrollerer, om en rolle er valgt.
    public bool CheckSelectedRole(bool roleSelected)
    {
        if (!roleSelected)
        {
            _message.ShowError("Vælg en rolle.");
            return false;
        }

        return true;
    }


    // Kontrollerer, om en bruger er valgt.
    public bool CheckSelectedUser()
    {
        if (SelectedUser == null)
        {
            _message.ShowError("Vælg en bruger.");
            return false;
        }

        return true;
    }


    public void SetUserDetails( string username, string firstName, string lastName, UserRole role, string password)
    {
        if (SelectedUser == null)
        {
            _message.ShowError("Vælg en bruger.");
            return;
        }
        //opdaterer oplysninger direkte på den valgte bruger
        SelectedUser.Username = username.Trim();
        SelectedUser.FirstName = firstName.Trim();
        SelectedUser.LastName = lastName.Trim();
        SelectedUser.Role = role;
        SelectedUser.SetPassword(password);
    }

    // Opdaterer den valgte bruger og viser besked om resultatet.
    public async Task<bool> UpdateUser(string password,string repeatPassword)
    {
        if (SelectedUser == null)
        {
            _message.ShowError("Vælg en bruger, der skal redigeres.");
            return false;
        }

        // Kontrollerer, at de to adgangskoder er ens.
        if (password != repeatPassword)
        {
            _message.ShowError("Adgangskoderne er ikke ens.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(SelectedUser.Username) || 
            string.IsNullOrWhiteSpace(SelectedUser.FirstName) || 
            string.IsNullOrWhiteSpace(SelectedUser.LastName) || 
            string.IsNullOrWhiteSpace(SelectedUser.Password))
        {
            _message.ShowError("Alle felter skal udfyldes.");
            return false;
        }

        try
        {
            //sætter den valgte rolle og adgangskode før brugeren bliver gemt i databasen
            SelectedUser.Role = SelectedRole;
            SelectedUser.SetPassword(password);

            await _userRepository.UpdateUser(SelectedUser);
        }
        catch (ArgumentException ex)
        {
            _message.ShowError(ex.Message);
            return false;
        }

        catch (Exception)
        {
            _message.ShowError("Brugeren kunne ikke opdateres. Prøv igen.");
            return false;
        }

        _message.ShowInfo("Brugeren er opdateret.");

        // Henter listen igen. LoadUsers håndterer eventuelle fejl.
        await LoadUsers();

        UpdateSucceeded?.Invoke();

        return true;
    }

  
}
