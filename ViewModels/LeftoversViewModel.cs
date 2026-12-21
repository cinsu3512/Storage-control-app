using System.ComponentModel;
using System.Collections.ObjectModel;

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
        public ObservableCollection<LeftoversTitle> Titles { get; } = new() { new LeftoversTitle() };
        public ObservableCollection<LeftoverRow> Products { get; } = new()
        {
            new LeftoverRow { Name = "Кофе молотый", Category = "Напитки", Price = 450, Amount = 18 },
            new LeftoverRow { Name = "Чай черный", Category = "Напитки", Price = 320, Amount = 27 },
            new LeftoverRow { Name = "Сахар", Category = "Бакалея", Price = 80, Amount = 42 },
            new LeftoverRow { Name = "Печенье овсяное", Category = "Сладости", Price = 95, Amount = 56 }
        };
        public LeftoverRow? SelectedProduct { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public class LeftoverRow
    {
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public int Price { get; set; }
        public int Amount { get; set; }
    }
}