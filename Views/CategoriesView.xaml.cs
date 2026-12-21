using System.Windows.Controls;
using Project.ViewModels;

namespace Project.Views;

public partial class CategoriesView : UserControl
{
    public CategoriesView()
    {
        DataContext = new CategoriesViewModel();
        InitializeComponent();
    }
}