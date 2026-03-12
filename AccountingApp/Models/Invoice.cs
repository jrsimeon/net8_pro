namespace AccountingApp.Models;

public class Invoice
{
    public int Id { get; set; }
    public required Customer Customer { get; set; }
    public List<InvoiceItem> Items { get; set; } = new();

    public decimal TotalAmount()
    {
        return Items.Sum(i => i.Total);
    }
}