using System.Windows.Controls;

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
}