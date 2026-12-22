using Project.Models;
namespace Project.Interfaces
{
    public interface IDialogService
    {
        Product? ShowAddProductDialog(Product? product = null);
        Category? ShowAddCategoryDialog(Category? category = null);
        Sale? ShowAddSaleDialog(Sale? sale = null);
        void ShowError(string message);
    }
}