using System.Windows.Controls;
using Project.ViewModels;

namespace Project.Views;

public partial class LeftoversView : UserControl
{
    public LeftoversView()
    {
        DataContext = new LeftoversViewModel();
        InitializeComponent();
    }
}