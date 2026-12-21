using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace My_PortA.ViewModel
{
    //Implementerer INotifyPropertyChanged
    //Bruges til at informere vores View om ændringer i ViewModel propertiesne

    public class NotifyPropertyChanged : INotifyPropertyChanged
    {
        //Event der aktiveres når property ændres
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            //Udløser event og sender navnet på den ændrede property
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
