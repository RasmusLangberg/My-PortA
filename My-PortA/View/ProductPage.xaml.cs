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
    /// Interaction logic for ProductPage.xaml
    /// </summary>
    /// 
    //håndterer visning af produktoversigten
    public partial class ProductPage : Page
    {
        private ProductViewModel _viewModel; //gemmer en reference til productviewmodel

        public ProductPage(ProductViewModel viewModel) //constructor modtager productviewmodel
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = viewModel;
        }

        private void Tilbage_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).VisHovedMenu();
        }
        //Event handler for ændringer i søgefeltet
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        //Event handler aktiveres når valg i Datagrid ændres
        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void EditProductClick(object sender, RoutedEventArgs e) //håndterer brugerens valg om at redigere et produkt
        {
            //tjekker om brugeren har valgt et produkt

            if (_viewModel.SelectedOverviewProduct == null) 
            {
                MessageBox.Show("Du skal vælge en vare.");
                return;
            }
            _viewModel.LoadEditingProduct();
            if (_viewModel.SelectedProduct == null)
            {
                return;

            }
            NavigationService.Navigate(new AddProductPage(_viewModel, true));
        }

        private void AddProductClick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddProductPage(_viewModel));
        }
    }
}
