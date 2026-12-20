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
    /// Interaction logic for EditProductPage.xaml
    /// </summary>
    public partial class EditProductPage : Page
    {
        public EditProductPage(ProductViewModel view)
        {
            InitializeComponent();
            DataContext = view;

        }

        private void Tilbage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
