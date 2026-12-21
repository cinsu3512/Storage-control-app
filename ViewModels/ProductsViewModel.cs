using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Project.Services.Command;
using Project.Models;
using Project.Interfaces;
using Microsoft.EntityFrameworkCore;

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

        public Product? SelectedProduct { get; set; }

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
                            db.Products.Add(result);
                            db.SaveChanges();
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
                            SelectedProduct = result;
                            db.SaveChanges();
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
                            db.Products.Remove(SelectedProduct);
                            db.SaveChanges();
                        }));
            }
        }

        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();
        public ObservableCollection<ProductTitle> Titles { get; } = new() { new ProductTitle() };

        public ProductsViewModel(IDialogService dialogService)
        {
            this.dialogService = dialogService;
            db.Database.EnsureCreated();
            db.Products.Load();
            Products = db.Products.Local.ToObservableCollection();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName]string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}