using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Tahaluf_Resturant.Models;

namespace Tahaluf_Resturant.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ModelContext _context;
        public HomeController(ILogger<HomeController> logger, ModelContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var categories=_context.Categories.ToList();
            return View(categories);
        }


        public IActionResult GetProductsByCategory(int id)
        {
            var products = _context.Products.Where(x => x.CategoryId==id).ToList();
            return View(products);
        }

        //Add This Action 
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
