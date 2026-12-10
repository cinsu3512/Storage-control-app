using Project.Models;
using System.Windows;
using Project.Views;
using Project.Interfaces;
 
namespace Project.Services.Dialog
{
    public class DefaultDialogService : IDialogService
    {
        public Product? ShowAddProductDialog()
        {
            var window = new AddProductView
            {
                Owner = Application.Current.MainWindow
            };
            return window.ShowDialog() == true ? window.Product : null;
    }
    }
}