using System.Windows;
using MyApp.ViewModels;
using Project.Services.Dialog;

namespace Project.Views;

public partial class AddProductView : Window
{
    public AddProductView()
    {
        DataContext = new AddProductViewModel(new DefaultDialogService());
        InitializeComponent();
    }
}