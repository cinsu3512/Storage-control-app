using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows;
using Project.Services.Command;
using Project.Models;
using Project.Views;
using Project.Interfaces;
namespace Project.ViewModels
{
    public class ProductsViewModel : INotifyPropertyChanged
    {
        ApplicationContext db = new ApplicationContext();
        IDialogService dialogService;

        private RelayCommand? addProductCommand;
        public RelayCommand AddProductCommand
        {
            get
            {
                return addProductCommand ??
                    (addProductCommand = new RelayCommand(obj =>
                    {
                        dialogService.ShowAddProductDialog();
                    }));
            }
        }

        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();

        public ProductsViewModel(IDialogService dialogService)
        {
            this.dialogService = dialogService;
            db.Database.EnsureCreated();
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