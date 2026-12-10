using System.Windows;
using Project.Models;

namespace Project.Views;

public partial class AddProductView : Window
{
    public Product? Product { get; set; }
    public AddProductView()
    {
        InitializeComponent();
    }
}