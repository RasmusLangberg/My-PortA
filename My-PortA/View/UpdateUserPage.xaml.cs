using System.Windows.Controls;
using System.Windows;
using My_PortA.ViewModel;
using My_PortA.Model;

namespace My_PortA.View;

public partial class UpdateUserPage : Page
{
    public UpdateUserPage(UserViewModel userViewModel)
    {
        InitializeComponent();

        // Genbruger brugeradministrationens ViewModel.
        DataContext = userViewModel;
        if (userViewModel.SelectedUser != null)
        {
            // Viser den valgte brugers nuværende rolle.
            if (userViewModel.SelectedUser.Role == UserRole.Admin)
            {
                RoleComboBox.SelectedIndex = 0;
            }
            else
            {
                RoleComboBox.SelectedIndex = 1;
            }
            // Udfylder adgangskodefeltet.
            PasswordTextBox.Text = userViewModel.SelectedUser.Password;

            // Udfylder gentag-feltet med den eksisterende adgangskode.
            RepeatPasswordTextBox.Text =
                userViewModel.SelectedUser.Password;
        }
    }




    // Henter de gemte oplysninger og går tilbage uden at gemme ændringerne.
    private async void Annuller_Click(object sender, RoutedEventArgs e)
    {
        UserViewModel viewModel = (UserViewModel)DataContext;

        bool hentet = await viewModel.LoadUsers();

        // Bliver på siden, hvis listen ikke kunne hentes.
        if (!hentet)
        {
            return;
        }

        viewModel.SelectedUser = null;

        if (NavigationService.CanGoBack)
        {
            NavigationService.GoBack();
        }
    }




    // Overfører felternes indhold til den valgte bruger og gemmer via ViewModel.
    private async void GemAendringer_Click(object sender, RoutedEventArgs e)
    {
        UserViewModel viewModel = (UserViewModel)DataContext;

        // ViewModel kontrollerer, om en bruger er valgt.
        if (!viewModel.CheckSelectedUser())
        {
            return;
        }

        // ViewModel kontrollerer, om en rolle er valgt.
        if (!viewModel.CheckSelectedRole(RoleComboBox.SelectedIndex != -1))
        {
            return;
        }


        User user = viewModel.SelectedUser;

            // Overfører oplysningerne fra felterne til brugerobjektet.
            user.Username = UsernameTextBox.Text.Trim();
            user.FirstName = FirstNameTextBox.Text.Trim();
            user.LastName = LastNameTextBox.Text.Trim();

            if (RoleComboBox.SelectedIndex == 0)
            {
                user.Role = UserRole.Admin;
            }
            else
            {
                user.Role = UserRole.Employee;
            }

            user.SetPassword(PasswordTextBox.Text);

            // Går kun tilbage, hvis brugeren blev opdateret.
            bool opdateret = await viewModel.UpdateUser(
            PasswordTextBox.Text,
            RepeatPasswordTextBox.Text);

            if (opdateret && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
       
    }



}