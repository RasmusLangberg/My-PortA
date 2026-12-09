using System.Windows.Controls;
using My_PortA.Database;
using My_PortA.Repository;
using My_PortA.ViewModel;
using System.Windows;

namespace My_PortA.View;

public partial class UserAdministrationPage : Page
{
    public UserAdministrationPage()
    {
        InitializeComponent();

        // Opretter et repository-objekt, som kan kontakte databasen.
        UserRepository userRepository = new UserRepository();

        // Opretter ViewModel og giver den repository-objektet.
        UserViewModel userViewModel = new UserViewModel(userRepository);

        // Sidens bindinger skal hente oplysninger fra denne ViewModel.
        DataContext = userViewModel;

        // Henter brugerne, når siden bliver indlæst.
        Loaded += async (sender, e) =>
        {
            try
            {
                await userViewModel.LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kunne ikke hente brugerne: " + ex.Message);
            }
        };
    }

    // Når Tilbage trykkes, vises hovedmenuen igen.
    private void Tilbage_Click(
        object sender, System.Windows.RoutedEventArgs e)
    {
        ((MainWindow)System.Windows.Application.Current.MainWindow)
            .VisHovedMenu();
    }

    //Opretter CreateUserPage.
    //Kaldes via Click="OpretBruger_Click" på knappen i UserAdministrationPage.xaml.
   // Åbner formularen og giver den samme ViewModel som brugerlisten.
   private void OpretBruger_Click(object sender, RoutedEventArgs e)
   {
       CreateUserPage createUserPage = new CreateUserPage();
   
       // Overfører brugeradministrationssidens ViewModel til formularen.
       createUserPage.DataContext = DataContext;
   
       NavigationService.Navigate(createUserPage);
   }

    // Sletter den valgte bruger, hvis sletningen bekræftes.
    private async void SletBruger_Click(object sender, RoutedEventArgs e)
    {
        UserViewModel viewModel = (UserViewModel)DataContext;

        if (viewModel.SelectedUser == null)
        {
            MessageBox.Show("Vælg en bruger.");
            return;
        }

        var svar = MessageBox.Show(
            "Vil du slette " + viewModel.SelectedUser.Username + "?",
            "Slet bruger",
            MessageBoxButton.YesNo);

        if (svar == MessageBoxResult.Yes)
        {
            try
            {
                await viewModel.DeleteUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kunne ikke slette brugeren: " + ex.Message);
            }
        }
    }

    // Åbner redigeringssiden med den valgte bruger i samme ViewModel.
    private void RedigerBruger_Click(object sender, RoutedEventArgs e)
    {
        UserViewModel viewModel = (UserViewModel)DataContext;

        if (viewModel.SelectedUser == null)
        {
            MessageBox.Show("Vælg en bruger.");
            return;
        }

        NavigationService.Navigate(new UpdateUserPage(viewModel));
    }
}
