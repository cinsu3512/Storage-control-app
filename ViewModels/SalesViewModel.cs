using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Project.Interfaces;
using Project.Models;
using Project.Services.Command;
using System.Windows;
using System.Windows.Data;

namespace Project.ViewModels
{
    public class SalesTitle
    {
        public string Id { get; set; } = "ID";
        public string Products { get; set; } = "Содержимое";
        public string Price { get; set; } = "Общая сумма";
    }
    public class SalesViewModel : INotifyPropertyChanged
    {
        private readonly ApplicationContext db = new ApplicationContext();
        private readonly IDialogService dialogService;
        private string searchId = "";
        private DateTime? dateFrom;
        private DateTime? dateTo;

        public ObservableCollection<SalesTitle> Titles { get; } = new() { new SalesTitle() };
        public ObservableCollection<SalesRow> Sales { get; set; } = new();
        public SalesRow? SelectedSale { get; set; }
        public ICollectionView FilteredSales { get; private set; } = null!;

        public string SearchId
        {
            get => searchId;
            set
            {
                if (searchId == value) return;
                searchId = value;
                OnPropertyChanged();
                FilteredSales.Refresh();
            }
        }

        public DateTime? DateFrom
        {
            get => dateFrom;
            set
            {
                if (dateFrom == value) return;
                dateFrom = value;
                OnPropertyChanged();
                FilteredSales.Refresh();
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
                FilteredSales.Refresh();
            }
        }

        private RelayCommand? addProductCommand;
        public RelayCommand AddProductCommand
        {
            get
            {
                return addProductCommand ?? (addProductCommand = new RelayCommand(obj =>
                {
                    Sale? result = dialogService.ShowAddSaleDialog();
                    if (result == null) return;
                    Sale sale = new Sale { SaleDate = result.SaleDate };
                    foreach (SaleItem item in result.SaleItems)
                    {
                        Product product = db.Products.Find(item.ProductId)
                            ?? throw new InvalidOperationException("Товар продажи не найден.");
                        product.Amount -= item.Quantity;
                        sale.SaleItems.Add(new SaleItem
                        {
                            Sale = sale,
                            Product = product,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            Price = item.Price
                        });
                    }
                    db.Sales.Add(sale);
                    db.SaveChanges();
                    Reload();
                }));
            }
        }

        private RelayCommand? redactProductCommand;
        public RelayCommand RedactProductCommand
        {
            get
            {
                return redactProductCommand ?? (redactProductCommand = new RelayCommand(obj =>
                {
                    if (SelectedSale == null) return;
                    Sale? result = dialogService.ShowAddSaleDialog(SelectedSale.Sale);
                    if (result == null) return;
                    Sale existing = db.Sales.Include(s => s.SaleItems).Single(s => s.Id == SelectedSale.Sale.Id);
                    existing.SaleDate = result.SaleDate;
                    foreach (SaleItem item in existing.SaleItems)
                    {
                        Product product = db.Products.Find(item.ProductId)
                            ?? throw new InvalidOperationException("Товар продажи не найден.");
                        product.Amount += item.Quantity;
                    }
                    db.SaleItems.RemoveRange(existing.SaleItems);
                    existing.SaleItems.Clear();
                    foreach (SaleItem item in result.SaleItems)
                    {
                        Product product = db.Products.Find(item.ProductId)
                            ?? throw new InvalidOperationException("Товар продажи не найден.");
                        product.Amount -= item.Quantity;
                        existing.SaleItems.Add(new SaleItem
                        {
                            Sale = existing,
                            SaleId = existing.Id,
                            Product = product,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            Price = item.Price
                        });
                    }
                    db.SaveChanges();
                    Reload();
                }));
            }
        }

        private RelayCommand? deleteProductCommand;
        public RelayCommand DeleteProductCommand
        {
            get
            {
                return deleteProductCommand ?? (deleteProductCommand = new RelayCommand(obj =>
                {
                    if (SelectedSale == null) return;
                    Sale sale = db.Sales
                        .Include(item => item.SaleItems)
                        .Single(item => item.Id == SelectedSale.Sale.Id);
                    foreach (SaleItem item in sale.SaleItems)
                    {
                        Product product = db.Products.Find(item.ProductId)
                            ?? throw new InvalidOperationException("Товар продажи не найден.");
                        product.Amount += item.Quantity;
                    }
                    db.Sales.Remove(sale);
                    db.SaveChanges();
                    Reload();
                }));
            }
        }

        public SalesViewModel(IDialogService dialogService)
        {
            this.dialogService = dialogService;
            db.Database.EnsureCreated();
            FilteredSales = CollectionViewSource.GetDefaultView(Sales);
            FilteredSales.Filter = MatchesSaleFilter;
            Reload();
        }

        private void Reload()
        {
            Sales.Clear();
            foreach (Sale sale in db.Sales.Include(s => s.SaleItems).ThenInclude(si => si.Product))
            {
                string products = string.Join(", ", sale.SaleItems.Select(item =>
                    $"{item.Product.Name} x{item.Quantity}"));
                decimal price = sale.SaleItems.Sum(item => item.Quantity * item.Price);
                Sales.Add(new SalesRow
                {
                    Id = sale.Id,
                    Products = products,
                    Price = price,
                    Sale = sale
                });
            }
            FilteredSales.Refresh();
        }

        private bool MatchesSaleFilter(object item)
        {
            if (item is not SalesRow sale) return false;

            string query = SearchId.Trim();
            bool matchesId = query.Length == 0
                || sale.Id.ToString().Contains(query, StringComparison.Ordinal);
            DateTime saleDate = sale.Sale.SaleDate.Date;
            bool matchesFrom = DateFrom == null || saleDate >= DateFrom.Value.Date;
            bool matchesTo = DateTo == null || saleDate <= DateTo.Value.Date;
            return matchesId && matchesFrom && matchesTo;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class SalesRow
    {
        public int Id { get; set; }
        public string Products { get; set; } = "";
        public decimal Price { get; set; }
        public Sale Sale { get; set; } = null!;
    }
}