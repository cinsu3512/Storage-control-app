using System.ComponentModel;
using System.Collections.ObjectModel;
using Project.Models;

namespace Project.ViewModels
{
     public class CategoryTitle
    {
        public string Name { get; set; } = "Название";
    }
    public class CategoriesViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<CategoryTitle> Titles { get; } = new() { new CategoryTitle() };
        public ObservableCollection<CategoryRow> Products { get; } = new()
        {
            new CategoryRow { Name = "Напитки" },
            new CategoryRow { Name = "Бакалея" },
            new CategoryRow { Name = "Сладости" }
        };
        public CategoryRow? SelectedProduct { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public class CategoryRow
    {
        public string Name { get; set; } = "";
    }
   
}