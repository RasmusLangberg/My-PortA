using System.Windows.Controls;
using System.Windows;
using My_PortA.Model;
using My_PortA.ViewModel;
using My_PortA.Services;

namespace My_PortA.View;

public partial class CreateUserPage : Page
{
    // Bruges til at vise fejl og information.
    private readonly IMessage _message;

    public CreateUserPage(IMessage message) // UserviewModel userViewModel? RL
    {
        InitializeComponent();

        // Gemmer beskedservicen, så siden kan bruge den.
        _message = message;

        //datacontext = Userviewmodel? RL

    }






    // Annullerer oprettelsen og går tilbage til den forrige side.
    private void Annuller_Click(
        object sender, System.Windows.RoutedEventArgs e)
    {
        if (NavigationService.CanGoBack)
        {
            NavigationService.GoBack();
        }
        
        
    }
    
    
    
    // Kaldes via Click="OpretBruger_Click" i CreateUserPage.xaml.
    
    private async void OpretBruger_Click(object sender, RoutedEventArgs e)
    {
        // Finder den ViewModel, som siden har fået via DataContext.
        if (DataContext is not UserViewModel userViewModel)
        {
            _message.ShowError("Fejl, prøv igen.");
          
            return;
        }
      
        // ViewModel kontrollerer, om en rolle er valgt.
        if (!userViewModel.CheckSelectedRole(RoleComboBox.SelectedIndex != -1))
        {
            return;
        }

        UserRole role;

        if (RoleComboBox.SelectedIndex == 0)
        {
            role = UserRole.Admin;
        }
        else if (RoleComboBox.SelectedIndex == 1)
        {
            role = UserRole.Employee;
        }
        else
        {
            return;
        }
         
        // ViewModel gemmer brugeren og viser besked om resultatet.
        bool oprettet = await userViewModel.CreateUser(
            UsernameTextBox.Text,
            FirstNameTextBox.Text,
            LastNameTextBox.Text,
            role,
            PasswordInput.Password,
            RepeatPasswordInput.Password);

        // Går kun tilbage, hvis brugeren blev oprettet.
        if (oprettet && NavigationService.CanGoBack)
        {
            NavigationService.GoBack();
        }
    }
}