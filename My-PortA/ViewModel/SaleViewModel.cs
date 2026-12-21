using My_PortA.Model;

using My_PortA.Repository;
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
using System.Windows.Navigation;

namespace My_PortA.ViewModel
{
    public class SaleViewModel : NotifyPropertyChanged
    {


        //Relays
        public ICommand PurchaseProductsCommand { get; }

        public ICommand ClearShoppingcartCommand { get; }

        public ICommand AddToBasketCommand { get; }

        public ICommand ReturnToMainMenuCommand { get; }


        //viewmodels
       private ProductViewModel _productViewModel;


        
        //Interfaces
        private IMessage _message { get; }
        private ISaleRepository _saleRepository;
        private IProductRepository _productRepository;



        //Lists
        private ObservableCollection<Product> _productsInCart;

        public ObservableCollection<Product> ProductsFromProductViewModel { get; set; }  //alle individuelle lagerenheder fra productviewmodel

        public ObservableCollection<Product> ProductsForSale { get; set; } //kun EN repræsentation af hver produktvariant(samme SKU vises ikke flere gange)

        




        public ObservableCollection<Product> ProductsInCart
        {
            get { return _productsInCart; }
            set 
            {
                _productsInCart = value;
                OnPropertyChanged(nameof(ProductsInCart));
            }
        }

        private DateTime _dateOfSale = DateTime.Now;


        //beregner den samlede pris i kurven
        public decimal TotalPrice => ProductsInCart.Sum(p => p.Price);



        private Product _selectedProduct;

        public  Product SelectedProduct
        {
            get { return _selectedProduct; }
            set 
            { 
                _selectedProduct = value;
                OnPropertyChanged(nameof(SelectedProduct));
            }
        }
        private int _quantity;
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                try
                {
                    _quantity = value;
                    OnPropertyChanged(nameof(Quantity));
                }
                catch
                {
                    _message.ShowError("Antal skal være et tal");
                }
                
            }
        }



        public SaleViewModel(ProductViewModel productViewModel, IMessage message, ISaleRepository sale, IProductRepository productRepository)
        {
            ProductsFromProductViewModel = productViewModel.Products;

            ProductsForSale = new ObservableCollection<Product>();

            //når lagerlisten ændres bliver produktoversigtens opbygget igen med EN vare per SKU
            ProductsFromProductViewModel.CollectionChanged += (sender, e) =>
            {
                ProductsForSale.Clear();

                foreach (var group in ProductsFromProductViewModel.GroupBy(p => p.SKU))
                {
                    ProductsForSale.Add(group.First());
                }
            };



            _productsInCart = new ObservableCollection<Product>();

            _saleRepository = sale;

            _message = message;

           _productRepository = productRepository;

            PurchaseProductsCommand = new RelayCommand(Parameter => PurchaseProducts());

            ClearShoppingcartCommand = new RelayCommand(Parameter => ClearShoppingcart());

            AddToBasketCommand = new RelayCommand(Parameter => AddProductToCart());

            _productViewModel = productViewModel;
        }



        public async void PurchaseProducts()
        {
            if (ProductsInCart.Count != 0 ) 
            {
        
                var Products = ProductsInCart;

                List<Product> SoldProducts = Products.ToList(); 

                var sale = new Sale(SoldProducts, TotalPrice);

                await _saleRepository.AddSaleToDatabase(_dateOfSale, TotalPrice); //tilføjer tidspunkt og fulde pris til databasen, så man kan så det op senere eller lave månedopgørelse -RL

                foreach (var cartProduct in ProductsInCart) // Går igenem ProductsInCart én vare ad gangen og leder efter samme ProductID i lagerlisten, og sletter fra lageret -RL
                {
                    var stockProduct = ProductsFromProductViewModel.FirstOrDefault(p => p.SKU == cartProduct.SKU);

                    if (stockProduct != null)
                    {
                            //fjerner den solgte produkt fra lagerlisten og databasen
                        ProductsFromProductViewModel.Remove(stockProduct);

                       await _productRepository.DeleteProduct(stockProduct.ProductID);

                       await _productViewModel.LoadProducts();

                    }
                }
                ProductsForSale.Clear();

                foreach (var group in ProductsFromProductViewModel.GroupBy(p=> p.SKU))
                {
                    ProductsForSale.Add(group.First());
                }

                _message.ShowInfo("Salg gennemført");

                //genopbygger produktoversigten så den afspejler den opdaterede lager
                ProductsInCart.Clear();

            }
            else
            {
                _message.ShowError("Din inkøbskurv er tom. Du skal tilføje produkter til indkøbskurven før du kan afslutte dit køb");
            }
        }



        public void AddProductToCart()
        {
            if (SelectedProduct != null)
            {
                var product = ProductsFromProductViewModel.FirstOrDefault(p => p.SKU == SelectedProduct.SKU);

                if (product != null)
                {
                    //tller hvor mange produkter af den valgte SKU der er på lager og allerede i kurven
                    int availableStock = ProductsFromProductViewModel.Count(p => p.SKU == product.SKU);

                    int alreadyInCart = ProductsInCart.Count(p => p.SKU == product.SKU);

                    //kontrollerer at brugeren kun kan tilføje et positivt tal
                    if (Quantity<=0)
                    {
                        
                            _message.ShowError("Antallet skal være større end 0.");
                            return;
                        
                    }
                    //forhindrer at der tilføjes flere produkter til kurven end der findes på lager
                    if (Quantity + alreadyInCart >availableStock)
                    {
                        _message.ShowError("Du kan ikke tilføje flere produkter, end der er på lager.");
                        return;
                    }
                    //tilføjer det valgte antal produkter til kurven
                    for (int i = 0; i < Quantity; i++)
                    {
                        ProductsInCart.Add(product);
                    }
                }
            }
            else
            {
                _message.ShowError("Du skal vælge et produkt du gerne vil tilføje");
                return;
            }

            OnPropertyChanged(nameof(TotalPrice));
        }

        public void ClearShoppingcart()
        {
            _productsInCart.Clear();
            OnPropertyChanged(nameof(TotalPrice)); // opdatere prisen
        }

       

    }
}
