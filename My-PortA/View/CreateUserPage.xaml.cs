using System.Windows.Controls;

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
}