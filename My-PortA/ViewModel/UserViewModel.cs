using System.Collections.ObjectModel;
using System.ComponentModel;
using My_PortA.Model;
using My_PortA.Repository;
using Microsoft.AspNetCore.Identity;

namespace My_PortA.ViewModel;

public class UserViewModel : INotifyPropertyChanged
{
    // Bruges til at lave adgangskodens hash, før brugeren gemmes.
    private readonly PasswordHasher<User> _passwordHasher = 
        new PasswordHasher<User>();
    
    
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
    
    

    public event PropertyChangedEventHandler? PropertyChanged;

// Giver brugerfladen besked om, hvilken property der er ændret.
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(propertyName));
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
    
    // Modtager oplysningerne fra formularen.
    // Laver adgangskodens hash og sender brugeren til repository.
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
            "");
    
        string passwordHash =
            _passwordHasher.HashPassword(user, password);
    
        user.SetPasswordHash(passwordHash);
    
        await _userRepository.CreateUser(user);
    }
}
