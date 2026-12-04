using My_PortA.Model;
using Projekt_Reolmarked.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Media3D;
using System.IO;
using System.Text.Json;

namespace My_PortA.ViewModel
{
    public class ProductViewModel : INotifyBase
    {
        private ProductOverview productOverview;

        public ObservableCollection<Product> Products { get; set; }
        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        private string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "My_PortA", "products.json");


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

        private int _price;
        public int Price
        {
            get { return _price; }
            set
            {
                _quantity = value;
                OnPropertyChanged(nameof(Price));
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


        public ProductViewModel()
        {
            productOverview = new ProductOverview();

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


            Product product = new Product(sku, Name, Price, Category, Quantity, COO, Description);

            product.Colour = Colour;
            product.Material = Material;
            product.Size = Size;


            Products.Add(product);
            productOverview.CreateProduct(product);

            SaveProducts();

            Name = "";
            Price = 0;
            Category = "";
            Quantity = 0;
            COO = "";
            Description = "";
            Colour = "";
            Material = "";
            Size = "";

            MessageBox.Show("Produktet er nu tilføjet!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void SaveProducts()
        {
            string folder = Path.GetDirectoryName(filePath);

            Directory.CreateDirectory(folder);

            string json = JsonSerializer.Serialize(Products,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(filePath, json);
        }

        public void LoadProducts()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);

                List<Product> savedProducts =
                    JsonSerializer.Deserialize<List<Product>>(json);

                Products.Clear();

                foreach (Product product in savedProducts)
                {
                    Products.Add(product);
                }
            }
        }

    }
}
