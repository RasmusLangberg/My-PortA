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

    // Åbner formularen og giver den samme ViewModel som brugerlisten.
    private void OpretBruger_Click(
        object sender, System.Windows.RoutedEventArgs e)
    {
        CreateUserPage createUserPage = new CreateUserPage();
        createUserPage.DataContext = DataContext;
        NavigationService.Navigate(createUserPage);
    }

    private void DataGrid_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {

    }
}