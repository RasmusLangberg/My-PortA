using My_PortA.Repository;
using My_PortA.Services;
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
    /// Interaction logic for SalePage.xaml
    /// </summary>
    public partial class SalePage : Page
    {
       

        private readonly ProductViewModel Product;

        private readonly ISaleRepository Sale;

        private readonly IMessage Msg;

        private MainWindow _mainWindow;

       


        public SalePage(ProductViewModel product, IMessage msg, ISaleRepository sale, SaleViewModel sale1, MainWindow main )
        {
            InitializeComponent();
            Product = product; 
            Msg = msg;
            Sale = sale;
           
            _mainWindow = main;

            DataContext = sale1;

        }

       

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.VisHovedMenu();
        }
    }
}
