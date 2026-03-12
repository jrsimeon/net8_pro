using Microsoft.AspNetCore.Mvc.RazorPages;
using AccountingApp.Data;
using AccountingApp.Models;

namespace AccountingApp.Pages.Products;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public List<Product> Products { get; set; } = new();

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        Products = _context.Products.ToList();
    }
}