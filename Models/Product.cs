using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; } = 0;
        public string Description { get; set; } = "";
        public int Amount { get; set; } = 0;

        public int CategoryId { get; set; }
        required public Category Category { get; set; }

    }
}
