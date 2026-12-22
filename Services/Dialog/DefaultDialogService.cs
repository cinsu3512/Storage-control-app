using Project.Models;
using System.Windows;
using Project.Views;
using Project.Interfaces;
using MyApp.ViewModels;
using Project.ViewModels;
 
namespace Project.Services.Dialog
{
    public class DefaultDialogService : IDialogService
    {
        public void ShowError(string message)
        {
            MessageBox.Show(
                Application.Current.MainWindow,
                message,
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }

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

        public Category? ShowAddCategoryDialog(Category? category)
        {
            AddCategoryView window = new AddCategoryView
            {
                Owner = Application.Current.MainWindow
            };
            if (category != null)
            {
                ((AddCategoryViewModel)window.DataContext).CategoryToAdd = category;
                window.Title = "Редактировать категорию";
            }
            var dialogResult = window.ShowDialog();
            return dialogResult == true ? ((AddCategoryViewModel)window.DataContext).CategoryToAdd : null;
        }

        public Sale? ShowAddSaleDialog(Sale? sale)
        {
            AddSaleView window = new AddSaleView
            {
                Owner = Application.Current.MainWindow
            };
            if (sale != null)
            {
                ((AddSaleViewModel)window.DataContext).SaleToAdd = CloneSale(sale);
                window.Title = "Редактировать продажу";
            }
            var dialogResult = window.ShowDialog();
            return dialogResult == true ? ((AddSaleViewModel)window.DataContext).SaleToAdd : null;
        }

        private static Sale CloneSale(Sale sale)
        {
            Sale clone = new Sale
            {
                Id = sale.Id,
                SaleDate = sale.SaleDate
            };
            foreach (SaleItem item in sale.SaleItems)
            {
                clone.SaleItems.Add(new SaleItem
                {
                    Id = item.Id,
                    SaleId = item.SaleId,
                    Sale = clone,
                    ProductId = item.ProductId,
                    Product = item.Product,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }
            return clone;
        }
    }
}