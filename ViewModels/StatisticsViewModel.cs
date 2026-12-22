using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.ViewModels
{
    public class StatisticsViewModel : INotifyPropertyChanged
    {
        private readonly ApplicationContext db = new ApplicationContext();
        private DateTime? dateFrom;
        private DateTime? dateTo;
        private int selectedCategoryId;
        private decimal totalSalesAmount;
        private int unitsSold;
        private int salesCount;

        public ObservableCollection<StatisticsCategory> Categories { get; } = new();
        public ObservableCollection<TopProductStatistic> TopProducts { get; } = new();

        public DateTime? DateFrom
        {
            get => dateFrom;
            set
            {
                if (dateFrom == value) return;
                dateFrom = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public DateTime? DateTo
        {
            get => dateTo;
            set
            {
                if (dateTo == value) return;
                dateTo = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public int SelectedCategoryId
        {
            get => selectedCategoryId;
            set
            {
                if (selectedCategoryId == value) return;
                selectedCategoryId = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public decimal TotalSalesAmount
        {
            get => totalSalesAmount;
            private set
            {
                if (totalSalesAmount == value) return;
                totalSalesAmount = value;
                OnPropertyChanged();
            }
        }

        public int UnitsSold
        {
            get => unitsSold;
            private set
            {
                if (unitsSold == value) return;
                unitsSold = value;
                OnPropertyChanged();
            }
        }

        public int SalesCount
        {
            get => salesCount;
            private set
            {
                if (salesCount == value) return;
                salesCount = value;
                OnPropertyChanged();
            }
        }

        public StatisticsViewModel()
        {
            db.Database.EnsureCreated();
            Categories.Add(new StatisticsCategory { Id = 0, Name = "Все категории" });
            foreach (Category category in db.Categories.AsNoTracking().OrderBy(category => category.Name))
            {
                Categories.Add(new StatisticsCategory
                {
                    Id = category.Id,
                    Name = category.Name
                });
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            List<SaleItem> items = db.SaleItems
                .Include(item => item.Sale)
                .Include(item => item.Product)
                    .ThenInclude(product => product.Category)
                .AsNoTracking()
                .ToList();

            List<SaleItem> filteredItems = items.Where(item =>
            {
                DateTime saleDate = item.Sale.SaleDate.Date;
                bool matchesDateFrom = DateFrom == null || saleDate >= DateFrom.Value.Date;
                bool matchesDateTo = DateTo == null || saleDate <= DateTo.Value.Date;
                bool matchesCategory = SelectedCategoryId == 0
                    || item.Product.CategoryId == SelectedCategoryId;
                return matchesDateFrom && matchesDateTo && matchesCategory;
            }).ToList();

            TotalSalesAmount = filteredItems.Sum(item => item.Price * item.Quantity);
            UnitsSold = filteredItems.Sum(item => item.Quantity);
            SalesCount = filteredItems.Select(item => item.SaleId).Distinct().Count();

            TopProducts.Clear();
            int rank = 1;
            foreach (var productGroup in filteredItems
                .GroupBy(item => item.ProductId)
                .Select(group => new
                {
                    Product = group.First().Product,
                    Quantity = group.Sum(item => item.Quantity)
                })
                .OrderByDescending(group => group.Quantity)
                .ThenBy(group => group.Product.Name))
            {
                TopProducts.Add(new TopProductStatistic
                {
                    Rank = rank++,
                    ProductName = productGroup.Product.Name,
                    CategoryName = productGroup.Product.Category.Name,
                    Quantity = productGroup.Quantity
                });
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class StatisticsCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class TopProductStatistic
    {
        public int Rank { get; set; }
        public string ProductName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public int Quantity { get; set; }
    }
}
