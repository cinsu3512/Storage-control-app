using System.Windows.Controls;
using Project.ViewModels;

namespace Project.Views;

public partial class SalesView : UserControl
{
    public SalesView()
    {
        DataContext = new SalesViewModel();
        InitializeComponent();
    }
}