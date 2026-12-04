using My_PortA.View;
using My_PortA.ViewModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace My_PortA
{
    public partial class MainWindow : Window
    {
        private ProductViewModel productViewModel;

        public MainWindow()
        {
            InitializeComponent();

            productViewModel = new ProductViewModel();
        }
        
        // Skjuler siden i MainFrame og viser hovedmenuens knapper igen jf. Mainwindow xaml's grid med "HomePageGrid"
        public void VisHovedMenu()
        {
            MainFrame.Visibility = Visibility.Collapsed;
            HomePageGrid.Visibility = Visibility.Visible;
        }
        
        //Skjuler hovedmneu og åbner brugeradministration i Mainframe
        private void Brugeradministration_Click(object sender, RoutedEventArgs e)
        {
            HomePageGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new My_PortA.View.UserAdministrationPage());
        }
        
        private void Produktoversigt_Click(object sender, RoutedEventArgs e)
        {
            HomePageGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;

            MainFrame.Navigate(new ProductPage(productViewModel));
        }

        private void AdministrerProdukt_Click(object sender, RoutedEventArgs e)
        {
            HomePageGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;

            MainFrame.Navigate(new ProductAdministrationPage(productViewModel));
        }
        
        

}