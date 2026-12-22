using System.Windows.Controls;
using Project.ViewModels;
using Project.Services.Dialog;

namespace Project.Views;

public partial class SalesView : UserControl
{
    public SalesView()
    {
        DataContext = new SalesViewModel(new DefaultDialogService());
        InitializeComponent();
    }
}