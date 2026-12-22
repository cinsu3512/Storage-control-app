using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Project.Services.Command;
using Project.Models;
using Project.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Data;

namespace Project.ViewModels
{
    public class ProductTitle
    {
        public string Name { get; set; } = "Название";
        public string Description { get; set; } = "Описание";
        public string Category { get; set; } = "Категория";
        public string Price { get; set; } = "Цена";
    }
    
    public class ProductsViewModel : INotifyPropertyChanged
    {
        ApplicationContext db = new ApplicationContext();
        IDialogService dialogService;
        private string searchText = "";
        private int selectedCategoryId;

        public Product? SelectedProduct { get; set; }
        public ICollectionView FilteredProducts { get; private set; } = null!;

        private RelayCommand? addProductCommand;
        public RelayCommand AddProductCommand
        {
            get
            {
                return addProductCommand ??
                    (addProductCommand = new RelayCommand(obj =>
                        {
                            Product? result = dialogService.ShowAddProductDialog();
                            if (result == null) return;
                            result.Category = db.Categories.Find(result.CategoryId)
                                ?? throw new InvalidOperationException("Выбранная категория не найдена.");
                            db.Products.Add(result);
                            db.SaveChanges();
                            FilteredProducts.Refresh();
                        }));
            }
        }

        private RelayCommand? redactProductCommand;
        public RelayCommand RedactProductCommand
        {
            get
            {
                return redactProductCommand ??
                    (redactProductCommand = new RelayCommand(obj =>
                        {
                            if (SelectedProduct == null) return;
                            Product? result = dialogService.ShowAddProductDialog(SelectedProduct);
                            if (result == null) return;
                            result.Category = db.Categories.Find(result.CategoryId)
                                ?? throw new InvalidOperationException("Выбранная категория не найдена.");
                            SelectedProduct = result;
                            db.SaveChanges();
                            FilteredProducts.Refresh();
                        }));
            }
        }

        private RelayCommand? deleteProductCommand;
        public RelayCommand DeleteProductCommand
        {
            get
            {
                return deleteProductCommand ??
                    (deleteProductCommand = new RelayCommand(obj =>
                        {
                            if (SelectedProduct == null) return;
                            if (db.SaleItems.Any(item => item.ProductId == SelectedProduct.Id))
                            {
                                dialogService.ShowError("Нельзя удалить товар, так как он используется в продажах.");
                                return;
                            }
                            db.Products.Remove(SelectedProduct);
                            db.SaveChanges();
                            FilteredProducts.Refresh();
                        }));
            }
        }

        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();
        public ObservableCollection<Category> Categories { get; } = new();
        public ObservableCollection<ProductTitle> Titles { get; } = new() { new ProductTitle() };

        public string SearchText
        {
            get => searchText;
            set
            {
                if (searchText == value) return;
                searchText = value;
                OnPropertyChanged();
                FilteredProducts.Refresh();
            }
        }

        public int SelectedCategoryId
        {
            get => selectedCategoryId;
            set
            {
                if (selectedCategoryId == value) return;
                selectedCategoryId = value;
                OnPropertyChanged();
                FilteredProducts.Refresh();
            }
        }

        public ProductsViewModel(IDialogService dialogService)
        {
            this.dialogService = dialogService;
            db.Database.EnsureCreated();
            db.Categories.Load();
            Categories.Add(new Category { Id = 0, Name = "Все категории" });
            foreach (Category category in db.Categories.Local)
                Categories.Add(category);
            db.Products.Include(product => product.Category).Load();
            Products = db.Products.Local.ToObservableCollection();
            FilteredProducts = CollectionViewSource.GetDefaultView(Products);
            FilteredProducts.Filter = MatchesProductFilter;
        }

        private bool MatchesProductFilter(object item)
        {
            if (item is not Product product) return false;
            if (SelectedCategoryId != 0 && product.CategoryId != SelectedCategoryId)
                return false;

            string query = SearchText.Trim();
            return query.Length == 0
                || product.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || product.Description.Contains(query, StringComparison.OrdinalIgnoreCase);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName]string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}