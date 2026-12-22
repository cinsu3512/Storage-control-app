using System.Windows.Controls;
using Project.ViewModels;
using Project.Services.Dialog;

namespace Project.Views;

public partial class CategoriesView : UserControl
{
    public CategoriesView()
    {
        DataContext = new CategoriesViewModel(new DefaultDialogService());
        InitializeComponent();
    }
}