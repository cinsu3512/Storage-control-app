using Project.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.Now;

    public List<SaleItem> SaleItems { get; set; } = new();
}
