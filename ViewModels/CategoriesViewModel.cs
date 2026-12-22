using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using Project.Services.Command;
using Project.Models;
using Project.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace Project.ViewModels
{
    public class CategoryTitle
    {
        public string Name { get; set; } = "Название";
    }
    public class CategoriesViewModel : INotifyPropertyChanged
    {
        private readonly ApplicationContext db = new ApplicationContext();
        private readonly IDialogService dialogService;
        private string searchText = "";

        public Category? SelectedCategory { get; set; }

        public ObservableCollection<CategoryTitle> Titles { get; } = new() { new CategoryTitle() };
        public ObservableCollection<Category> Categories { get; set; } = new();
        public ICollectionView FilteredCategories { get; private set; } = null!;

        public string SearchText
        {
            get => searchText;
            set
            {
                if (searchText == value) return;
                searchText = value;
                OnPropertyChanged();
                FilteredCategories.Refresh();
            }
        }

        private RelayCommand? addProductCommand;
        public RelayCommand AddProductCommand
        {
            get
            {
                return addProductCommand ?? (addProductCommand = new RelayCommand(obj =>
                {
                    Category? result = dialogService.ShowAddCategoryDialog();
                    if (result == null) return;
                    db.Categories.Add(result);
                    db.SaveChanges();
                    FilteredCategories.Refresh();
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
                    if (SelectedCategory == null) return;
                    Category? result = dialogService.ShowAddCategoryDialog(SelectedCategory);
                    if (result == null) return;
                    db.SaveChanges();
                    FilteredCategories.Refresh();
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
                    if (SelectedCategory == null) return;
                    if (db.Products.Any(product => product.CategoryId == SelectedCategory.Id))
                    {
                        dialogService.ShowError("Нельзя удалить категорию, так как к ней привязаны товары.");
                        return;
                    }
                    db.Categories.Remove(SelectedCategory);
                    db.SaveChanges();
                    FilteredCategories.Refresh();
                }));
            }
        }

        public CategoriesViewModel(IDialogService dialogService)
        {
            this.dialogService = dialogService;
            db.Database.EnsureCreated();
            db.Categories.Load();
            Categories = db.Categories.Local.ToObservableCollection();
            FilteredCategories = CollectionViewSource.GetDefaultView(Categories);
            FilteredCategories.Filter = MatchesCategoryFilter;
        }

        private bool MatchesCategoryFilter(object item)
        {
            return item is Category category
                && (SearchText.Trim().Length == 0
                    || category.Name.Contains(SearchText.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}