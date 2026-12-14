using System.Windows;
using MyApp.ViewModels;

namespace Project.Views;

public partial class AddProductView : Window
{
    public AddProductView()
    {
        DataContext = new AddProductViewModel();
        InitializeComponent();
    }
}