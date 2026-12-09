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


    // Henter de gemte oplysninger igen og går tilbage uden at gemme ændringerne.
    private async void Annuller_Click(object sender, RoutedEventArgs e)
    {
        UserViewModel viewModel = (UserViewModel)DataContext;

        try
        {
            await viewModel.LoadUsers();
            viewModel.SelectedUser = null;

            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kunne ikke hente brugerlisten: " + ex.Message);
        }
    }

    // Overfører felternes indhold til den valgte bruger og gemmer via ViewModel.
    private async void GemAendringer_Click(object sender, RoutedEventArgs e)
    {
        UserViewModel viewModel = (UserViewModel)DataContext;

        if (viewModel.SelectedUser == null)
        {
            MessageBox.Show("Vælg en bruger.");
            return;
        }

        if (PasswordTextBox.Text != RepeatPasswordTextBox.Text)
        {
            MessageBox.Show("Adgangskoderne er ikke ens.");
            return;
        }

        if (RoleComboBox.SelectedIndex == -1)
        {
            MessageBox.Show("Vælg en rolle.");
            return;
        }

        try
        {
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

            // ViewModel kalder repository og henter den opdaterede liste.
            await viewModel.UpdateUser();


            MessageBox.Show("Brugeren er opdateret.");

            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kunne ikke opdatere brugeren: " + ex.Message);
        }
    }



}