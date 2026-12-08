using My_PortA.Model;
using My_PortA.Repository;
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

        public ItemStock ItemStocks { get; set; }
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

        private string _price;
        public string Price
        {
            get { return _price; }
            set
            {
                _price = value;
                OnPropertyChanged(nameof(Category));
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


        public ProductViewModel(IProductRepository productRepository)
        {
            _repository = productRepository;

            Products = new ObservableCollection<Product>();

            AddProductCommand = new RelayCommand(parameter => AddProduct());

            LoadProducts();
        }


        public void AddProduct()
        {
            string skuCat = "";
             
            if (Category == "Tøj")
            {
                skuCat = "TOJ";
            }
            else if (Category == "Fiskegrej")
            {
                skuCat = "FIS";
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

            var ProductCount = Quantity;

            for (int i = 0; i<ProductCount; i++) 
            {
                ItemStocks.ProductStock.Add(product);
                Products.Add(product);
            }

            _repository.CreateProduct( sku, Name, Price, Category,  Size, Description, Material, COO)
           

            Name = "";
            Category = "";
            Quantity = 0;
            COO = "";
            Description = "";
            Colour = "";
            Material = "";
            Size = "";

            MessageBox.Show("Produkt(erne) er nu tilføjet!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        

        public void LoadProducts()
        {
            _repository.ReadAll();  
        }

    }
}
