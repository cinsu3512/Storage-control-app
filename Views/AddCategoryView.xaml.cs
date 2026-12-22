using System.Windows;
using Project.Services.Dialog;
using Project.ViewModels;

namespace Project.Views;

public partial class AddCategoryView : Window
{
    public AddCategoryView()
    {
        DataContext = new AddCategoryViewModel(new DefaultDialogService());
        InitializeComponent();
    }
}
