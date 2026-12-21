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
using My_PortA.ViewModel;

namespace My_PortA.View
{
    /// <summary>
    /// Interaction logic for AddProductPage.xaml
    /// </summary>
    /// 
    public partial class AddProductPage : Page
    {
        public AddProductPage(ProductViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.IsEditing = false;
        }

        public AddProductPage(ProductViewModel viewModel, bool isEditing)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.IsEditing = isEditing;
        }

        private void Tilbage_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ProductViewModel viewModel)
            {
                //resetter de valgte produkter, så der ikke ligger gamle valg tilbage efter tilbage knap er trykket
                viewModel.SelectedOverviewProduct = null;
                viewModel.SelectedProduct = null;
            }
            NavigationService.GoBack(); //returnerer til forrige side
        }
    }
}
