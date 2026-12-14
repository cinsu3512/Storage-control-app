using Project.Models;
using System.Windows;
using Project.Views;
using Project.Interfaces;
using MyApp.ViewModels;
 
namespace Project.Services.Dialog
{
    public class DefaultDialogService : IDialogService
    {
        public Product? ShowAddProductDialog(Product? product)
        {
            AddProductView window = new AddProductView
            {
                Owner = Application.Current.MainWindow
            };
            if (product != null)
            {
                ((AddProductViewModel)window.DataContext).ProductToAdd = product;
                window.Title = "Редактировать товар";
            }
            var dialogResult = window.ShowDialog();            
            return dialogResult == true ? ((AddProductViewModel)window.DataContext).ProductToAdd : null;
        }
    }
}