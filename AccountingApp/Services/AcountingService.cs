using AccountingApp.Models;

namespace AccountingApp.Services;

public class AccountingService
{
    public List<Customer> Customers = new();
    public List<Product> Products = new();
    public List<Invoice> Invoices = new();

    public void AddCustomer(Customer c)
    {
        Customers.Add(c);
    }

    public void AddProduct(Product p)
    {
        Products.Add(p);
    }

    public void AddInvoice(Invoice inv)
    {
        Invoices.Add(inv);
    }
}