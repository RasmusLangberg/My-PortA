using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace My_PortA.ViewModel
{
    public class MainWindowViewModel
    {




        public ICommand ShowMainMenuCommand { get; }

        public MainWindowViewModel()
        {

            ShowMainMenuCommand = new RelayCommand(Parameter => VisHovedMenu());

        }


        public void VisHovedMenu()
        {
            //kode her
        }


    }
}
