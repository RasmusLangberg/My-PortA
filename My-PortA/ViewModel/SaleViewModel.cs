using My_PortA.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace My_PortA.ViewModel
{
    public class SaleViewModel : NotifyPropertyChanged
    {

        private ObservableCollection<Product> _products;

        public ObservableCollection<Product> Products
        {
            get { return _products; }
            set 
            { 
                _products = value;
                OnPropertyChanged(nameof(Products));
            }
        }

        private DateTime _dateOfSale;

        public  DateTime DateOfSale
        {
            get { return _dateOfSale; }
            set 
            { 
                _dateOfSale = value; 
                OnPropertyChanged($"{nameof(DateOfSale)}");
            }
        }

        private decimal _totalPrice;

        public decimal TotalPrice
        {
            get { return _totalPrice; }
            set 
            { 
                _totalPrice = value;
                OnPropertyChanged(nameof(DateOfSale));
            }
        }

        private Product _selectedItem;

        public  Product SelectedItem
        {
            get { return _selectedItem; }
            set 
            { 
                _selectedItem = value;
                OnPropertyChanged(nameof(_selectedItem));
            }
        }


        public SaleViewModel()
        {





        }






    }
}
