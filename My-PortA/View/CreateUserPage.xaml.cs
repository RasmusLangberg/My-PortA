using System.Windows.Controls;
using System.Windows;
using My_PortA.Model;
using My_PortA.ViewModel;

namespace My_PortA.View;

public partial class CreateUserPage : Page
{
    public CreateUserPage()
    {
        InitializeComponent();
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
            MessageBox.Show("Fejl, prøv igen.");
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
            MessageBox.Show("Vælg en rolle.");
            return;
        }
          // Kontrollerer, at de to indtastede adgangskoder er ens.
        if (PasswordInput.Password != RepeatPasswordInput.Password)
        {
            MessageBox.Show("Adgangskoderne er ikke ens.");
            return;
        }
        try
        {
            // Sender felternes indhold til ViewModel.
            // ViewModel laver hashen og sender brugeren videre til repository.
            await userViewModel.CreateUser(
                UsernameTextBox.Text,
                FirstNameTextBox.Text,
                LastNameTextBox.Text,
                role,
                PasswordInput.Password);

            MessageBox.Show("Brugeren er oprettet.");

            // Vender tilbage til brugerlisten, når brugeren er gemt.
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
        catch (Exception ex)
        {
     
            MessageBox.Show("Brugeren kunne ikke oprettes: " + ex.Message);
        }
    }
}