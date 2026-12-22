using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Project.Interfaces;
using Project.Models;
using Project.Services.Command;
using System.Windows;
using Project.Views;

namespace MyApp.ViewModels
{
    public class AddProductViewModel : INotifyPropertyChanged
    {
        private readonly ApplicationContext db = new ApplicationContext();
        private readonly IDialogService dialogService;
        private Product productToAdd = new Product { Category = null! };
        private string priceInput = "";
        private string amountInput = "";

        public ObservableCollection<Category> Categories { get; private set; } = new();

        public Product ProductToAdd
        {
            get => productToAdd;
            set
            {
                productToAdd = value;
                PriceInput = value.Price.ToString(CultureInfo.CurrentCulture);
                AmountInput = value.Amount.ToString(CultureInfo.CurrentCulture);
                OnPropertyChanged();
            }
        }

        public string PriceInput
        {
            get => priceInput;
            set
            {
                priceInput = value;
                OnPropertyChanged();
            }
        }

        public string AmountInput
        {
            get => amountInput;
            set
            {
                amountInput = value;
                OnPropertyChanged();
            }
        }

        public AddProductViewModel(IDialogService dialogService)
        {
            this.dialogService = dialogService;
            db.Database.EnsureCreated();
            db.Categories.Load();
            Categories = db.Categories.Local.ToObservableCollection();
        }

        private RelayCommand? saveProduct;
        public RelayCommand SaveProduct
        {
            get
            {
                return saveProduct ??
                    (saveProduct = new RelayCommand(obj =>
                    {
                        if (string.IsNullOrWhiteSpace(ProductToAdd.Name))
                        {
                            dialogService.ShowError("Введите название товара.");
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
                        if (string.IsNullOrWhiteSpace(AmountInput))
                        {
                            dialogService.ShowError("Введите количество товара.");
                            return;
                        }
                        if (!int.TryParse(
                                AmountInput,
                                NumberStyles.Integer,
                                CultureInfo.CurrentCulture,
                                out int amount))
                        {
                            dialogService.ShowError("Введите целое число в поле количества.");
                            return;
                        }
                        if (price < 0)
                        {
                            dialogService.ShowError("Цена товара не может быть отрицательной.");
                            return;
                        }
                        if (amount < 0)
                        {
                            dialogService.ShowError("Количество товара не может быть отрицательным.");
                            return;
                        }
                        if (ProductToAdd.CategoryId == 0)
                        {
                            dialogService.ShowError("Выберите категорию товара.");
                            return;
                        }
                        ProductToAdd.Price = price;
                        ProductToAdd.Amount = amount;
                        Window? window = Application.Current.Windows.OfType<AddProductView>().FirstOrDefault();
                        if (window is not null)
                            window.DialogResult = true;
                    }));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName]string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
