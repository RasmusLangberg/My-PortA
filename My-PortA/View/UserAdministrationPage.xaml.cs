using System.Windows.Controls;
using My_PortA.Database;
using My_PortA.Repository;
using My_PortA.ViewModel;
using System.Windows;
using My_PortA.Services;

namespace My_PortA.View;

public partial class UserAdministrationPage : Page
{
    public UserAdministrationPage()
    {
        InitializeComponent();

        // Opretter et repository-objekt, som kan kontakte databasen.
        UserRepository userRepository = new UserRepository();

        // Opretter beskedservicen (exceptions)
        IMessage message = new Messages();


        // Opretter ViewModel og giver den repository og beskedservice.
        UserViewModel userViewModel = new UserViewModel(userRepository, message);

        // Sidens bindinger skal hente oplysninger fra denne ViewModel.
        DataContext = userViewModel;

        Loaded += async (sender, e) =>
        {
            await userViewModel.LoadUsers();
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
        // Opretter siden og giver den en beskedservice.
        CreateUserPage createUserPage = new CreateUserPage(new Messages());

        // Overfører brugeradministrationssidens ViewModel til formularen.
        createUserPage.DataContext = DataContext;
   
       NavigationService.Navigate(createUserPage);
   }





    // Sletter den valgte bruger, hvis sletningen bekræftes.
    private async void SletBruger_Click(object sender, RoutedEventArgs e)
    {
        UserViewModel viewModel = (UserViewModel)DataContext;

        // ViewModel kontrollerer, om en bruger er valgt.
        if (!viewModel.CheckSelectedUser())
        {
            return;
        }

        var svar = MessageBox.Show(
            "Vil du slette " + viewModel.SelectedUser.Username + "?",
            "Slet bruger",
            MessageBoxButton.YesNo);

        // ViewModel håndterer sletningen og viser besked om resultatet.
        if (svar == MessageBoxResult.Yes)
        {
            await viewModel.DeleteUser();
        }
    }





    // Åbner redigeringssiden med den valgte bruger i samme ViewModel.
    private void RedigerBruger_Click(object sender, RoutedEventArgs e)
    {
        UserViewModel viewModel = (UserViewModel)DataContext;

        if (!viewModel.CheckSelectedUser())
        {
            return;
        }

        NavigationService.Navigate(new UpdateUserPage(viewModel));
    }
}
