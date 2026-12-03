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
    }
    
    //Når Tilbage trykkes, kaldes VisHovedMenu() i MainWindow, så hovedmenuens knapper vises igen.
    private void Tilbage_Click(
        object sender, System.Windows.RoutedEventArgs e)
    {
        ((MainWindow)System.Windows.Application.Current.MainWindow)
            .VisHovedMenu();
    }

    //Opretter CreateUserPage.
    //Kaldes via Click="OpretBruger_Click" på knappen i UserAdministrationPage.xaml.
  
    private void OpretBruger_Click(
        object sender, System.Windows.RoutedEventArgs e)
    {
        NavigationService.Navigate(new CreateUserPage());
    }
}
