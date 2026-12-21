using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace My_PortA.ViewModel
{
    public class RelayCommand : ICommand
    {
        //RelayCommand gør det muligt at forbinde UI actions med metoder i vores ViewModels

        private readonly Action<object> _execute;
        private readonly Func<object, bool>? _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
        //bestemmer om kommandoen må udføres, f.eks hvis en knap skal være aktiv
        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        //udfører handlingen som er tilknyttet til kommandoen
        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        public event EventHandler? CanExecuteChanged;

        //informerer ui om at den skal tjekke at kommandoen stadig kan udføres
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

}
