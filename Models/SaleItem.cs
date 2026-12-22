using System.ComponentModel.DataAnnotations.Schema;
using Project.Models;

public class SaleItem
{
    public int Id { get; set; }

    public int SaleId { get; set; }
    public required Sale Sale { get; set; }

    public int ProductId { get; set; }
    public required Product Product { get; set; }

    public int Quantity { get; set; }
    public decimal Price { get; set; }

    [NotMapped]
    public string DisplayText => $"{Product?.Name} x{Quantity} - {Price}";
}
