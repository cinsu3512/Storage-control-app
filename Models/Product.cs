using System.ComponentModel;
namespace Project.Models
{
    public class Product : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Name { get; set; } = "Undefined";
        public string Category { get; set; } = "Undefined";
        public decimal Price { get; set; } = 0;
        public string Description { get; set; } = "";
        public int Amount { get; set; } = 0;

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}