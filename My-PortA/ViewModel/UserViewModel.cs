using System.Collections.ObjectModel;
using My_PortA.Model;
using My_PortA.Repository;

namespace My_PortA.ViewModel;

public class UserViewModel : NotifyPropertyChanged
{
    
    
    private readonly IUserRepository _userRepository;

    
    public ObservableCollection<User> Users { get; }
        = new ObservableCollection<User>();
    

    private User? _selectedUser;

// Forbundet til tabellens SelectedItem via bindingen SelectedUser.
    public User? SelectedUser
    {
        get { return _selectedUser; }
        set
        {
            _selectedUser = value;
            OnPropertyChanged(nameof(SelectedUser));
        }
    }
    
    

 
    // Konstruktør
    public UserViewModel(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    // Henter brugerne gennem repository og lægger dem i sidens brugerliste.
    public async Task LoadUsers()
    {
        List<User> users = await _userRepository.ReadAll();

        Users.Clear();

        foreach (User user in users)
        {
            Users.Add(user);
        }
        
    }

    
    // Opretter en ny bruger og sender oplysningerne til repository
    public async Task CreateUser(
        string username,
        string firstName,
        string lastName,
        UserRole role,
        string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Alle felter skal udfyldes.");
        }

        User user = new User(
            username.Trim(),
            firstName.Trim(),
            lastName.Trim(),
            role,
            password
            );

        await _userRepository.CreateUser(user);

    }

    // Sletter den markerede bruger gennem repository.
    // Henter derefter brugerlisten igen, så tabellen bliver opdateret.
    public async Task DeleteUser()
    {
        if (SelectedUser == null)
        {
            throw new ArgumentException("Vælg en bruger, der skal slettes.");
        }

        await _userRepository.DeleteUser(SelectedUser.UserId);

        SelectedUser = null;

        await LoadUsers();
    }

    
    public async Task UpdateUser()
    {
        if (SelectedUser == null)
        {
            throw new ArgumentException("Vælg en bruger, der skal redigeres.");
        }

        if (string.IsNullOrWhiteSpace(SelectedUser.Username) ||
            string.IsNullOrWhiteSpace(SelectedUser.FirstName) ||
            string.IsNullOrWhiteSpace(SelectedUser.LastName) ||
            string.IsNullOrWhiteSpace(SelectedUser.Password))
        {
            throw new ArgumentException("Alle felter skal udfyldes.");
        }

        await _userRepository.UpdateUser(SelectedUser);

        await LoadUsers();
    }
}
