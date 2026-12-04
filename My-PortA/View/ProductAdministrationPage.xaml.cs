using My_PortA.ViewModel;
using System;
using System.Collections.Generic;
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

namespace My_PortA.View
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class ProductAdministrationPage : Page
    {
        private ProductViewModel viewModel;

        public ProductAdministrationPage(ProductViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            DataContext = viewModel;
        }

        private void TilfoejProdukt_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddProductPage(viewModel));
        }

        private void Tilbage_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).VisHovedMenu();
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}

