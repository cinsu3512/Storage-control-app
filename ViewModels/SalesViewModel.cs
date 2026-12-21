using System.ComponentModel;
using System.Collections.ObjectModel;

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
        public ObservableCollection<SalesTitle> Titles { get; } = new() { new SalesTitle() };
        public ObservableCollection<SalesRow> Products { get; } = new()
        {
            new SalesRow { Id = 1, Products = "Кофе молотый x2, Чай черный x1", Price = 1220 },
            new SalesRow { Id = 2, Products = "Сахар x3, Печенье овсяное x2", Price = 430 }
        };
        public SalesRow? SelectedProduct { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public class SalesRow
    {
        public int Id { get; set; }
        public string Products { get; set; } = "";
        public int Price { get; set; }
    }
}