using System.Windows.Controls;
using My_PortA.Database;
using My_PortA.Repository;
using My_PortA.ViewModel;
using System.Windows;
using My_PortA.Services;

namespace My_PortA.View;

public partial class UserAdministrationPage : Page
{

   private IMessage _messagebox;

    private UserViewModel _userViewModel;

   
    
    public UserAdministrationPage(UserViewModel userViewModel, IMessage message)
    {
        InitializeComponent();

      
        _messagebox = message;
        _userViewModel = userViewModel;
        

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


        var besked = $"Vil du slette? {viewModel.SelectedUser.Username}";

        var svar = _messagebox.ShowChoice(besked,"Slet bruger");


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
