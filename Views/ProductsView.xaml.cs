using System.Windows.Controls;
using Project.Services.Dialog;

namespace Project.Views;

public partial class ProductsView : UserControl
{
    public ProductsView()
    {
        DataContext = new ViewModels.ProductsViewModel(new DefaultDialogService());
        InitializeComponent();  
    }
}