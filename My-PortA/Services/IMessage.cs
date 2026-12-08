using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Services
{
    public interface IMessage
    {
        void ShowError(string message);

        void ShowInfo(string message);


    }
}
