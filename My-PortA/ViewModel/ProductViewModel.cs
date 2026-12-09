using My_PortA.Model;
using My_PortA.Repository;
using My_PortA.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Media3D;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace My_PortA.ViewModel
{
    public class ProductViewModel : NotifyPropertyChanged
    {
        private readonly IProductRepository _repository;
        private readonly IMessage _message; 


       
        public ObservableCollection<Product> Products { get; set; }
        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        


        private string _name;
        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }



        private string _category;
        public string Category
        {
            get { return _category; }
            set
            {
                _category = value;
                OnPropertyChanged(nameof(Category));
            }
        }

        private decimal _price;
        public decimal Price
        {
            get { return _price; }
            set
            {
                _price = value;
                OnPropertyChanged(nameof(Price));
            }
        }

        private int _quantity;
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                _quantity = value;
                OnPropertyChanged(nameof(Quantity));
            }
        }

        private string _coo;
        public string COO
        {
            get { return _coo; }
            set
            {
                _coo = value;
                OnPropertyChanged(nameof(COO));
            }
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set
            {
                _description = value;
                OnPropertyChanged(nameof(Description));
            }
        }

        private string? _colour;
        public string? Colour
        {
            get { return _colour; }
            set
            {
                _colour = value;
                OnPropertyChanged(nameof(Colour));
            }
        }

        private string? _material;
        public string? Material
        {
            get { return _material; }
            set
            {
                _material = value;
                OnPropertyChanged(nameof(Material));
            }
        }

        private string? _size;
        public string? Size
        {
            get { return _size; }
            set
            {
                _size = value;
                OnPropertyChanged(nameof(Size));
            }
        }


        public ProductViewModel(IProductRepository productRepository, IMessage message)
        {
            _repository = productRepository;

            _message = message;

            Products = new ObservableCollection<Product>();

            AddProductCommand = new RelayCommand(parameter => AddProduct());

            LoadProducts();
        }


        public void AddProduct()
        {
            var ProductCount = Quantity;

            for (int i = 0; i < ProductCount; i++)
            {

                string skuCat = "";

                if (Category == "Tøj")
                {
                    skuCat = "TOJ";
                }
                else if (Category == "Fiskegrej")
                {
                    skuCat = "FIS"; //gadamm
                }
                else if (Category == "Skotøj")
                {
                    skuCat = "SKO";
                }
                else if (Category == "Andet")
                {
                    skuCat = "AND";
                }


                //the sku for category plus the four numbers so the program can make its own SKU
                string sku = skuCat + "-" + (Products.Count + 1).ToString("D4");

                var product = new Product(sku, Name, Category, COO, Price, Description, Colour, Material, Size); // objekt in memory

                var id = product.ProductID; // trækker id ud at det nye product som er oprettet (id bliver lavet ved hvert instans i constructor)

                _repository.CreateProduct(sku, Name, Price, Category, Size, Description, Material, COO, id, Colour ); // til databasen, som opretter objektet permenent

                
                Products.Add(product);
        
            }


            _message.ShowInfo("Produkt(erne) er blevet oprettet XD :3 o7 ");
        }

        

        public async Task LoadProducts()
        {
            
           List<Product> products = await _repository.ReadAll(); // tager listen som Readall retunere, og ligger den ind i en ny liste inde i denne metode. 

            Products.Clear(); // vi fjerne alle producter fra listen hvis der var nogle, så det stemmer overens med database (burde være tom når vi starter programmet)

            foreach (Product product in products)
            {
                Products.Add(product); // så indsætter vi alle produkter fra dataenbasen på vores obserablecolletion
            }

        }

    }
}
