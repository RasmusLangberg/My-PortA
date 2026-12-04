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
using System.Windows.Shapes;

namespace My_PortA.View
{
    /// <summary>
    /// Interaction logic for LoginView.xaml
    /// </summary>
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
        }
        //Metode der bliver kaldt, når brugeren trykker på Log ind

        private void LogInButton_Click(object sender, RoutedEventArgs e)
        {
            //Henter brugernavnet fra tekstfeltet
            string username = UsernameTextBox.Text;

            //Henter adgangskoden fra tekstfeltet
            string password = PasswordBox.Password;

            //Midlertidig test af Login knappen
            MessageBox.Show($"Brugernavn: {username}");
        }
    }
}
