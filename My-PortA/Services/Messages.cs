using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace My_PortA.Services
{
    class Messages : IMessage
    {
        //viser fejlbesked med fejl ikon og en ok knap
        public void ShowError(string message)
        {
            MessageBox.Show(message,"Fejl:",MessageBoxButton.OK, MessageBoxImage.Error);
        }
        //informations besked med informations ikon og ok knap
        public void ShowInfo(string message) 
        {

            MessageBox.Show(message, "", MessageBoxButton.OK, MessageBoxImage.Information);
        }
     
        //dialogboks med ja/nej valg muligheder som returnerer brugerens valg
        public MessageBoxResult ShowChoice(string message,string Caption)
        {
            return MessageBox.Show(message, Caption, MessageBoxButton.YesNo, MessageBoxImage.Question);
        }
    }
}
