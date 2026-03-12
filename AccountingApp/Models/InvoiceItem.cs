namespace AccountingApp.Models;

public class InvoiceItem
{
    public int Id { get; set; }  // Primary key

    public required Product Product { get; set; }
    public int Quantity { get; set; }

    public decimal Total => Product.Price * Quantity;
}