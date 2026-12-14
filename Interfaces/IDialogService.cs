using Project.Models;
namespace Project.Interfaces
{
    public interface IDialogService
    {
        Product? ShowAddProductDialog(Product? product = null);
    }
}