using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace My_PortA.Services
{
    // interface der definere metoder til visning af beskeder i systemet
    public interface IMessage
    {
        void ShowError(string message);

        void ShowInfo(string message);

        MessageBoxResult ShowChoice(string Message,string Caption);


    }
}
