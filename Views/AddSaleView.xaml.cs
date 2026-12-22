using System.Windows;
using Project.ViewModels;
using Project.Services.Dialog;

namespace Project.Views;

public partial class AddSaleView : Window
{
    public AddSaleView()
    {
        DataContext = new AddSaleViewModel(new DefaultDialogService());
        InitializeComponent();
    }
}
