using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.ViewModels
{
    public class LeftoversTitle
    {
        public string Name { get; set; } = "Название";
        public string Category { get; set; } = "Категория";
        public string Price { get; set; } = "Цена";
        public string Amount { get; set; } = "Количество";
    }
    public class LeftoversViewModel : INotifyPropertyChanged
    {
        private readonly ApplicationContext db = new ApplicationContext();
        private string searchText = "";
        private int? amountLimit;

        public ObservableCollection<LeftoversTitle> Titles { get; } = new() { new LeftoversTitle() };
        public ObservableCollection<Product> Products { get; private set; } = new();
        public Product? SelectedProduct { get; set; }
        public ICollectionView FilteredProducts { get; private set; } = null!;

        public string SearchText
        {
            get => searchText;
            set
            {
                if (searchText == value) return;
                searchText = value;
                OnPropertyChanged();
                FilteredProducts.Refresh();
            }
        }

        public int? AmountLimit
        {
            get => amountLimit;
            set
            {
                if (amountLimit == value) return;
                amountLimit = value;
                OnPropertyChanged();
                FilteredProducts.Refresh();
            }
        }

        public LeftoversViewModel()
        {
            db.Database.EnsureCreated();
            db.Products.Include(product => product.Category).Load();
            Products = db.Products.Local.ToObservableCollection();
            FilteredProducts = CollectionViewSource.GetDefaultView(Products);
            FilteredProducts.Filter = MatchesProductFilter;
            FilteredProducts.SortDescriptions.Add(
                new SortDescription(nameof(Product.Amount), ListSortDirection.Ascending));
        }

        private bool MatchesProductFilter(object item)
        {
            if (item is not Product product) return false;

            string query = SearchText.Trim();
            bool matchesName = query.Length == 0
                || product.Name.Contains(query, StringComparison.OrdinalIgnoreCase);
            bool matchesAmount = AmountLimit == null || product.Amount < AmountLimit.Value;
            return matchesName && matchesAmount;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}