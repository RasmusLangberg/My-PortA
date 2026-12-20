using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace My_PortA.Services
{
    class Messages : IMessage
    {
        public void ShowError(string message)
        {
            MessageBox.Show(message,"Fejl:",MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void ShowInfo(string message) 
        {

            MessageBox.Show(message, "", MessageBoxButton.OK, MessageBoxImage.Information);
        }
     

        public MessageBoxResult ShowChoice(string message,string Caption)
        {
            return MessageBox.Show(message, Caption, MessageBoxButton.YesNo, MessageBoxImage.Question);
        }
    }
}
