using System.Windows.Controls;
using Project.ViewModels;

namespace Project.Views;

public partial class StatisticsView : UserControl
{
    public StatisticsView()
    {
        DataContext = new StatisticsViewModel();
        InitializeComponent();
    }
}