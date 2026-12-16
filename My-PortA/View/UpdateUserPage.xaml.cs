using System.Windows.Controls;
using System.Windows;
using My_PortA.ViewModel;
namespace My_PortA.View;

public partial class UpdateUserPage : Page
{
    public UpdateUserPage(UserViewModel userViewModel)
    {
        InitializeComponent();

        // Genbruger brugeradministrationens ViewModel.
        DataContext = userViewModel;

        userViewModel.UpdateSucceeded += () =>
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        };

        if (userViewModel.SelectedUser != null)
        {
            userViewModel.SelectedRole = userViewModel.SelectedUser.Role;


            userViewModel.Password = userViewModel.SelectedUser.Password;
            userViewModel.RepeatPassword = userViewModel.SelectedUser.Password;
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

}