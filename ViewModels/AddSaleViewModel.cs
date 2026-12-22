using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using Microsoft.EntityFrameworkCore;
using Project.Interfaces;
using Project.Models;
using Project.Services.Command;
using Project.Views;

namespace Project.ViewModels
{
    public class AddSaleViewModel : INotifyPropertyChanged
    {
        private readonly ApplicationContext db = new ApplicationContext();
        private readonly IDialogService dialogService;
        private readonly Dictionary<int, int> originalSaleQuantities = new();
        private Sale saleToAdd = new Sale();
        private string quantityInput = "1";
        private string priceInput = "";

        public AddSaleViewModel(IDialogService dialogService)
        {
            this.dialogService = dialogService;
            db.Products.Load();
            foreach (Product product in db.Products.Local)
                Products.Add(product);
            FilteredProducts = CollectionViewSource.GetDefaultView(Products);
            FilteredProducts.Filter = MatchesProductFilter;
        }

        public Sale SaleToAdd
        {
            get => saleToAdd;
            set
            {
                saleToAdd = value;
                originalSaleQuantities.Clear();
                foreach (IGrouping<int, SaleItem> itemsByProduct in value.SaleItems.GroupBy(item => item.ProductId))
                    originalSaleQuantities[itemsByProduct.Key] = itemsByProduct.Sum(item => item.Quantity);
                OnPropertyChanged();
                OnPropertyChanged(nameof(SaleItems));
            }
        }

        public ObservableCollection<Product> Products { get; } = new();
        public ICollectionView FilteredProducts { get; private set; } = null!;
        public ObservableCollection<SaleItem> SaleItems => new ObservableCollection<SaleItem>(SaleToAdd.SaleItems);

        private string productSearch = "";
        public string ProductSearch
        {
            get => productSearch;
            set
            {
                if (productSearch == value) return;
                productSearch = value;
                OnPropertyChanged();
                FilteredProducts.Refresh();
            }
        }

        private Product? selectedProduct;
        public Product? SelectedProduct
        {
            get => selectedProduct;
            set
            {
                if (selectedProduct == value) return;
                selectedProduct = value;
                OnPropertyChanged();
                if (value != null)
                    PriceInput = value.Price.ToString(CultureInfo.CurrentCulture);
            }
        }

        public SaleItem? SelectedSaleItem { get; set; }

        public string QuantityInput
        {
            get => quantityInput;
            set
            {
                if (quantityInput == value) return;
                quantityInput = value;
                OnPropertyChanged();
            }
        }

        public string PriceInput
        {
            get => priceInput;
            set
            {
                if (priceInput == value) return;
                priceInput = value;
                OnPropertyChanged();
            }
        }

        private RelayCommand? addSaleItem;
        public RelayCommand AddSaleItem
        {
            get
            {
                return addSaleItem ?? (addSaleItem = new RelayCommand(obj =>
                {
                    if (SelectedProduct == null) return;
                    if (string.IsNullOrWhiteSpace(QuantityInput))
                    {
                        dialogService.ShowError("Введите количество товара.");
                        return;
                    }
                    if (!int.TryParse(
                            QuantityInput,
                            NumberStyles.Integer,
                            CultureInfo.CurrentCulture,
                            out int quantity))
                    {
                        dialogService.ShowError("Введите целое число в поле количества.");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(PriceInput))
                    {
                        dialogService.ShowError("Введите цену товара.");
                        return;
                    }
                    if (!decimal.TryParse(
                            PriceInput,
                            NumberStyles.Number,
                            CultureInfo.CurrentCulture,
                            out decimal price))
                    {
                        dialogService.ShowError("Введите корректную цену товара.");
                        return;
                    }
                    if (quantity < 0)
                    {
                        dialogService.ShowError("Количество товара не может быть отрицательным.");
                        return;
                    }
                    if (price < 0)
                    {
                        dialogService.ShowError("Цена товара не может быть отрицательной.");
                        return;
                    }
                    if (quantity == 0) return;

                    originalSaleQuantities.TryGetValue(SelectedProduct.Id, out int originalQuantity);
                    long quantityInSale = SaleToAdd.SaleItems
                        .Where(item => item.ProductId == SelectedProduct.Id)
                        .Sum(item => item.Quantity);
                    long availableQuantity = SelectedProduct.Amount + originalQuantity - quantityInSale;
                    if (quantity > availableQuantity)
                    {
                        dialogService.ShowError(
                            $"Недостаточно товара «{SelectedProduct.Name}» на складе. " +
                            $"Доступно для добавления: {Math.Max(availableQuantity, 0)}.");
                        return;
                    }

                    SaleToAdd.SaleItems.Add(new SaleItem
                    {
                        Sale = SaleToAdd,
                        SaleId = SaleToAdd.Id,
                        Product = SelectedProduct,
                        ProductId = SelectedProduct.Id,
                        Quantity = quantity,
                        Price = price > 0 ? price : SelectedProduct.Price
                    });
                    OnPropertyChanged(nameof(SaleItems));
                }));
            }
        }

        private RelayCommand? removeSaleItem;
        public RelayCommand RemoveSaleItem
        {
            get
            {
                return removeSaleItem ?? (removeSaleItem = new RelayCommand(obj =>
                {
                    if (SelectedSaleItem == null) return;
                    SaleToAdd.SaleItems.Remove(SelectedSaleItem);
                    OnPropertyChanged(nameof(SaleItems));
                }));
            }
        }

        private RelayCommand? saveSale;
        public RelayCommand SaveSale
        {
            get
            {
                return saveSale ?? (saveSale = new RelayCommand(obj =>
                {
                    if (SaleToAdd.SaleItems.Count == 0)
                    {
                        dialogService.ShowError("Добавьте хотя бы один товар в продажу.");
                        return;
                    }
                    Window? window = Application.Current.Windows.OfType<AddSaleView>().FirstOrDefault();
                    if (window is not null)
                        window.DialogResult = true;
                }));
            }
        }

        private bool MatchesProductFilter(object item)
        {
            if (item is not Product product) return false;
            string query = ProductSearch.Trim();
            return query.Length == 0
                || product.Name.Contains(query, StringComparison.OrdinalIgnoreCase);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
