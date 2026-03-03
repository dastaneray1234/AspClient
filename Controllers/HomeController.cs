using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AspClient.Models;
using System.Text.Json;

namespace AspClient.Controllers;

public class HomeController : Controller
{
    public async Task<IActionResult> Index()
    {
        var products = new List<ProductDTO>();

        using (var httpClient = new HttpClient())
        {
            using (var response = await httpClient.GetAsync("https://localhost:7112/api/products"))
            {
                var apiResponse = await response.Content.ReadAsStringAsync();

                products = JsonSerializer.Deserialize<List<ProductDTO>>(apiResponse);
            }

        }
        return View(products);

    }
}