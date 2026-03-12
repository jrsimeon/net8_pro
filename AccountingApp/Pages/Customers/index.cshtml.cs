using Microsoft.AspNetCore.Mvc.RazorPages;
using AccountingApp.Data;
using AccountingApp.Models;

namespace AccountingApp.Pages.Customers;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public List<Customer> Customers { get; set; } = new();

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        Customers = _context.Customers.ToList();
    }
}