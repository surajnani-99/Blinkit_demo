using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

public class IndexModel : PageModel
{
    public List<Product> Products { get; set; }

    public void OnGet()
    {
        Products = new List<Product>
        {
            new Product { Name = "Milk", Price = 50 },
            new Product { Name = "Bread", Price = 30 },
            new Product { Name = "Eggs", Price = 70 },
            new Product { Name = "Rice", Price = 120 },
            new Product { Name = "Apples", Price = 100 },
            new Product { Name = "Bananas", Price = 40 }
        };
    }
}

public class Product
{
    public string Name { get; set; }
    public int Price { get; set; }
}
