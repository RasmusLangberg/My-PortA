using My_PortA.Model;
using My_PortA.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Controls;
using System.Windows.Input;

namespace My_PortA.ViewModel
{
    public class SaleViewModel : NotifyPropertyChanged
    {

        public ICommand PurchaseProductsCommand { get; }

        public ICommand ClearShoppingcartCommand { get; }

        public ICommand AddToBasketCommand { get; }

        public ICommand ReturnToMainMenuCommand { get; }

        public ObservableCollection<Product> ProductsListFromProductViewModel { get; }

        public IMessage Message { get; }
        




        private ObservableCollection<Product> _productsInCart;

        public ObservableCollection<Product> ProductsInCart
        {
            get { return _productsInCart; }
            set 
            {
                _productsInCart = value;
                OnPropertyChanged(nameof(ProductsInCart));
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

        private Product _selectedProduct;

        public  Product SelectedProduct
        {
            get { return _selectedProduct; }
            set 
            { 
                _selectedProduct = value;
                OnPropertyChanged(nameof(_selectedProduct));
            }
        }

        private int _quantity;

        public int Quantity
        {
            get { return _quantity;; }
            set 
            { 
                _quantity = value; 
            
            }
        }



        public SaleViewModel(ProductViewModel productViewModel, IMessage message)
        {

            ProductsListFromProductViewModel = productViewModel.Products;

            Message = message;

            PurchaseProductsCommand = new RelayCommand(Parameter => PurchaseProducts());

            ClearShoppingcartCommand = new RelayCommand(Parameter => ClearShoppingcart());

            AddToBasketCommand = new RelayCommand(Parameter => AddProductToBasket());




        }

        public void PurchaseProducts()
        {
            if (ProductsInCart.Count != 0 && SelectedProduct.Quantity > 0 ) 
            {

                SelectedProduct.Quantity -= 1;
                
                ProductsInCart.Sum(Product => Product.Quantity);


            
            }
            else
            {

            }


        }

        public void AddProductToBasket(Product product)
        {
            SelectedProduct = product;

            SelectedProduct.Quantity -= 1;

            
            
            var line = new SaleLineItem(product, 1);



            

        }

        public void ClearShoppingcart()
        {
            _productsInCart.Clear();
        }

        public void ReturnToMainMenu()
        {

        }

    }
}
