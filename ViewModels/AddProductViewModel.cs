using System.ComponentModel;
using System.Runtime.CompilerServices;
using Project.Models;
using Project.Services.Command;
using System.Windows;
using Project.Views;

namespace MyApp.ViewModels
{
    public class AddProductViewModel : INotifyPropertyChanged
    {
        private Product productToAdd = new Product();
        public Product ProductToAdd
        {
            get { return productToAdd; }
            set
            {
                productToAdd = value;
                OnPropertyChanged("ProductToAdd");
            }
        }

        private RelayCommand? saveProduct;
        public RelayCommand SaveProduct
        {
            get
            {
                return saveProduct ??
                    (saveProduct = new RelayCommand(obj =>
                    {
                        Window? window = Application.Current.Windows.OfType<AddProductView>().FirstOrDefault();
                        if (window is not null)
                            window.DialogResult = true;
                    }));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName]string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}