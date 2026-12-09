using My_PortA.Model;
using My_PortA.Services;
using My_PortA.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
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

        private readonly ProductViewModel productView;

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
            if (ProductsInCart.Count != 0 ) 
            {
                
                
                
                
                
                ProductsInCart.Clear();
            }
            else
            {

            }


        }

        public void AddProductToBasket()
        {

            if (SelectedProduct != null) 
            {
               
                var product = SelectedProduct;
  
                if(productView.Quantity > 1)
                {


                    var matchingProducts = ProductsListFromProductViewModel.Where(p => p.Name == product.Name);


                    foreach (var matchingProduct in matchingProducts)
                    { 
                        ProductsInCart.Add(matchingProduct);
                    }

                
                    Message.ShowInfo("Dine produkter er blevet tilføjet til kurven");
               
                
                }
                else
                {
                    ProductsInCart.Add(product);
                    Message.ShowInfo("Dit produkt er blevet tilføjet til kurven");
                }
            
            }
            else
            {
                Message.ShowError("du skal vælge en produckt du gerne vil tilføje");
            }


            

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
