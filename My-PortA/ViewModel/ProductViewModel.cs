using My_PortA.Model;
using My_PortA.Repository;
using My_PortA.Services;
using System.Threading.Tasks;
using System;
using System.CodeDom;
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
using System.Linq;

namespace My_PortA.ViewModel
{
    public class ProductViewModel : NotifyPropertyChanged
    {

        //interfaces
        private readonly IProductRepository _repository;
        private readonly IMessage _message; 


        //lister
        public ObservableCollection<Product> Products { get; set; }
        public ObservableCollection<ProductOverview> ProductOverviewList { get; set; }

        private Product product1;


        // ICommand
        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand UpdateProductCommand { get; }
        public ICommand SaveProductCommand { get; }



        //Properties
        private string _name;
        public string Name
        {
            get { return _name; }
            set
            {  
                if(value.Length < 100 )
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
                else
                {
                    _message.ShowError("Navnet skal være under 100 tegn");
                }  
            }
        }


        private string _category;
        public string Category
        {
            get { return _category; }
            set
            {
                if (value.Length < 50) 
                {
                    _category = value;
                    OnPropertyChanged(nameof(Category));

                }
                else
                {
                    _message.ShowError("Navnet skal være under 50 tegn");
                }
                
                
            }
        }


        private decimal _price;
        public decimal Price
        {
            get { return _price; }
            set
            {
                try
                {
                    _price = value;
                    OnPropertyChanged(nameof(Price));

                }
                catch 
                {
                    _message.ShowError("Du skal indtaste et tal");
                }       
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
                    _message.ShowError("Du skal indtaste et tal");
                }
                
            }
        }


        private string _coo;
        public string COO
        {
            get { return _coo; }
            set
            {

                if (value.Length < 50) 
                {
                    _coo = value;
                    OnPropertyChanged(nameof(COO));
                }
                else
                {
                    _message.ShowError("Max 50 tegn");
                }
                
                
            }
        }


        private string _description;
        public string Description
        {
            get { return _description; }
            set
            { 
                if(value.Length < 200)
                {
                    _description = value;
                    OnPropertyChanged(nameof(Description));
                }
                else
                {
                    _message.ShowError("Max 200 tegn");
                }        
            }
        }


        private string? _colour;
        public string? Colour
        {
            get { return _colour; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    _colour = null;
                    OnPropertyChanged(nameof(Colour)); //farve behøves ikke på alle produkter, derfor kan den være null

                }


                else if (value.Any(char.IsDigit)) //Farve kan ikke være et tal
                {
                    _message.ShowError("Et tal er ikke et slags materiale");
                }

                else if(value.Length > 50)
                {
                    _message.ShowError("max 50 tegn");
                }
                else
                {
                    _colour = value;
                    OnPropertyChanged(nameof(Colour));
                }
            }
        }

        private string? _material;
        public string? Material
        {
            get { return _material; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _material = null;
                    OnPropertyChanged(nameof(Material)); //Materiale  behøves ikke på alle produkter, derfor kan den være null
                }

                else if (value.Any(char.IsDigit))
                {
                    _message.ShowError("Et tal er ikke et slags materiale"); //Materiale kan ikke være et tal
                }

                else if (value.Length > 50)
                {
                    _message.ShowError("Max 50 tegn");
                }


                else
                {
                    _material = value;
                    OnPropertyChanged(nameof(Material));
                }
            }
        }

        private string? _size;
        public string? Size
        {
            get { return _size; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _size = null;
                    OnPropertyChanged(nameof(Size)); //størrelse behøves ikke på alle produkter, derfor kan den være null
                }
                else if (value.Length < 30)
                {
                    _size = value;
                    OnPropertyChanged(nameof(Size));
                }
                else
                {
                    _message.ShowError("Størrelse må max være 30 tegn");
                }
            }
        }

        private bool _isEditing;

        public bool IsEditing
        {
            get { return _isEditing; }
            set
            {
                _isEditing = value;
                OnPropertyChanged(nameof(IsEditing));
                OnPropertyChanged(nameof(ButtonText));
            }
        }

        public string ButtonText
        {
            get
            {
                if (IsEditing)
                {
                    return "Gem ændringer";
                }
                else
                {
                    return "Tilføj produkt";
                }
            }
        }

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get { return _selectedProduct; }
            set
            {
                _selectedProduct = value;
                OnPropertyChanged(nameof(SelectedProduct));
            }
        }

        private ProductOverview? _selectedOverviewProduct;

        public ProductOverview? SelectedOverviewProduct
        {
            get { return _selectedOverviewProduct; }
            set
            {
                _selectedOverviewProduct = value;
                OnPropertyChanged(nameof(SelectedOverviewProduct));
            }
        }


        private Product _selectedItem;

        public  Product SelectedItem
        {
            get { return _selectedItem; }
            set 
            { 
                _selectedItem = value; 
                OnPropertyChanged($"{nameof(SelectedItem)}");

                if (_selectedItem != null)  // Når man vælger en item fra listen, så fylder dem data ud for brugen i textboxene
                {
                    Name = _selectedItem.Name;
                    Category = _selectedItem.Category;
                    Price = _selectedItem.Price;
                    COO = _selectedItem.COO;
                    Description = _selectedItem.Description;
                    Colour = _selectedItem.Colour;
                    Material = _selectedItem.Material;
                    Size = _selectedItem.Size;
                }
            }
        }




        //Constuctor
        public ProductViewModel(IProductRepository productRepository, IMessage message)
        {
            _repository = productRepository;
            _message = message;

            Products = new ObservableCollection<Product>();
            ProductOverviewList = new ObservableCollection<ProductOverview>();


            AddProductCommand = new RelayCommand(async parameter => await AddProduct());
            EditProductCommand = new RelayCommand(parameter => LoadEditingProduct());
            DeleteProductCommand = new RelayCommand(async parameter => await DeleteProduct());
            UpdateProductCommand = new RelayCommand(async parameter => await UpdateProduct());

            SaveProductCommand = new RelayCommand(async parameter =>
            {
                if (IsEditing)
                {
                    await UpdateProduct();
                }
                else
                {
                    await AddProduct();
                }
            });


            LoadProducts();
        }



        public async Task AddProduct()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Category) || Price <= 0 ||  Quantity <=0 ||  string.IsNullOrWhiteSpace(Description) || string.IsNullOrWhiteSpace(COO))
            {
                _message.ShowError("Udfyld alle obligatoriske felter");

                return;
            }

            var ProductCount = Quantity;



            var SKU = Product.GenerateSku(Name, Category);
            

            for (int i = 0; i < ProductCount; i++)
            {

                var product = new Product(SKU, Name, Category, COO, Price, Description, Colour, Material, Size); // objekt in memory

                var id = product.ProductID; // trækker id ud at det nye product som er oprettet (id bliver lavet ved hvert instans i constructor)

                await _repository.CreateProduct(SKU, Name, Price, Category, Size, Description, Material, COO, id, Colour);

                Products.Add(product);
        
            }
            if (ProductCount == 1) 
            {
                _message.ShowInfo("Produktet er blevet oprettet");

            }
            else
            {
                _message.ShowInfo("Produkterne er blevet oprettet");
            }
            
           await LoadProducts();
        }




        public async Task EditProduct()
        {
            var Product = SelectedItem;


            if (SelectedItem != null)
            {
                await _repository.UpdateProduct(Product.ProductID, Product.SKU, Name, Price, Category, Size, Description, Material, COO, Colour);
                await LoadProducts();
            }
           else
           {
                _message.ShowError("Du skal vælge et produkt fra listen der skal ændres");
           }
        }



        public void LoadEditingProduct()
        {
            if (SelectedOverviewProduct == null)
            {
                _message.ShowError("Vælg venligst et produkt.");
                return;
            }

            var product = Products.FirstOrDefault(p => p.SKU == SelectedOverviewProduct.SKU);

            if (product == null)
            {
                _message.ShowError("Produktet blev ikke fundet.");
                return;
            }

            SelectedProduct = product;

            var matchingProducts = Products.Where(p => p.SKU == product.SKU).ToList();

            Quantity = matchingProducts.Count;

            Name = product.Name;
            Category = product.Category;
            Price = product.Price;
            COO = product.COO;
            Description = product.Description;
            Colour = product.Colour;
            Material = product.Material;
            Size = product.Size;
        }


        public async Task LoadProducts()
        {
            try
            {
                List<Product> products = await _repository.ReadAll();

                Products.Clear();
                ProductOverviewList.Clear();

                foreach (Product product in products)
                {
                    Products.Add(product);
                }

                var groupedProducts = products.GroupBy(p => new {p.SKU});

                foreach (var group in groupedProducts)
                {
                    var product = group.First();

                    ProductOverviewList.Add(new ProductOverview
                    {
                        SKU = product.SKU,
                        Name = product.Name,
                        Category = product.Category,
                        Price = product.Price,
                        COO = product.COO,
                        Size = product.Size,
                        Material = product.Material,
                        Colour = product.Colour,
                        Description = product.Description,


                        Quantity = group.Count()
                    });
                }
            }
            catch (Exception ex)
            {
                _message.ShowInfo($"Fejl ved indlæsning af produkter: {ex.Message}");
            }

        }


        public async Task DeleteProduct()
        {
            if (SelectedOverviewProduct == null)
            {
                _message.ShowError("Vælg venligst et produkt.");
                return;
            }

            try
            {
                var matchingProducts = Products.Where(p => p.SKU == SelectedOverviewProduct.SKU).ToList();

                if (Quantity <= 0)
                {
                    _message.ShowError("Du skal vælge et antal du gerne vil slette");
                    return;
                }

                if (Quantity > matchingProducts.Count)
                {
                    _message.ShowError("Antallet større end mængde på lager");
                    return;
                }

                var productsToDelete = matchingProducts.Take(Quantity).ToList(); // tager antallet tilfældig var vores matching produter i listen over i en anden vaiable vi løber i igenenm og slettet, 

                foreach (var product in productsToDelete)
                {
                    await _repository.DeleteProduct(product.ProductID);
                    Products.Remove(product);
                }

                await LoadProducts();

                SelectedOverviewProduct = null;

                _message.ShowInfo("Produktgruppen er blevet slettet.");
            }
            catch (Exception ex)
            {
                _message.ShowError("Produkterne kunne ikke slettes: " + ex.Message);
            }
        }


        public async Task UpdateProduct()
        {
            if (SelectedProduct == null)
            {
                _message.ShowError("Vælg venligst et produkt.");
                return;
            }

            if (Quantity <= 0)
            {
                _message.ShowError("Du skal indtaste et antal større end 0");
                return;
            }

            try
            {
                var product = SelectedProduct;

                // Finder alle produkter med samme SKU
                var matchingProducts = Products.Where(p => p.SKU == product.SKU).ToList();

                // Opdaterer produktinformationen på alle eksisterende produkter
                foreach (var p in matchingProducts)
                {
                    await _repository.UpdateProduct(
                        p.ProductID,
                        p.SKU,
                        Name,
                        Price,
                        Category,
                        Size,
                        Description,
                        Material,
                        COO,
                        Colour);
                }

                // Sammenligner det nye antal med det nuværende antal
                if (Quantity > matchingProducts.Count)
                {
                    for (int i = matchingProducts.Count; i < Quantity; i++)
                    {
                        var newProduct = new Product( product.SKU, Name, Category, COO, Price, Description, Colour, Material, Size);

                        await _repository.CreateProduct(newProduct.SKU, newProduct.Name, newProduct.Price, newProduct.Category, newProduct.Size, newProduct.Description,  newProduct.Material, newProduct.COO, newProduct.ProductID, newProduct.Colour);
                    }
                }
                else if (Quantity < matchingProducts.Count)
                {
                    for (int i = matchingProducts.Count; i > Quantity; i--)
                    {
                        var p = matchingProducts[i - 1];

                        await _repository.DeleteProduct(p.ProductID);
                    }
                }

                await LoadProducts();

                _message.ShowInfo("Produktet er blevet opdateret.");
            }
            catch (Exception ex)
            {
                _message.ShowError("Produktet kunne ikke opdateres: " + ex.Message);
            }
        }



    }
}
