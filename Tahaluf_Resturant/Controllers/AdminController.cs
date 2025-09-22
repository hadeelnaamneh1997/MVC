using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tahaluf_Resturant.Models;

namespace Tahaluf_Resturant.Controllers
{
    public class AdminController : Controller
    {
        private readonly ModelContext _context;
        public AdminController(ModelContext context)
        {
            _context = context;
        }    
        public IActionResult Index()
        {
            //ViewBag:

            ViewBag.NumberOfCustomer = _context.Customers.Count();
            ViewBag.Sales = _context.Products.Sum(x => x.Sale);
            //ViewBag.MinPrice = _context.Products.Min(x => x.Price);
            //ViewBag.MaxPrice = _context.Products.Max(x => x.Price);
            
            //ViewData
            //ViewData["NumberOfCustomer"] = _context.Customers.Count();
            //ViewData["Sales"] = _context.Products.Sum(x => x.Sale);
            ViewData["MinPrice"]= _context.Products.Min(x => x.Price);
            ViewData["MaxPrice"] = _context.Products.Max(x => x.Price);

            //ViewBag.Customer = _context.Customers.ToList();

            var client=_context.Customers.ToList();
            var product=_context.Products.ToList();
            var model3 = Tuple.Create<IEnumerable<Customer>, IEnumerable<Product>>(client,product);


            return View(model3);
        }



        public IActionResult JoinTables()
        { 
            var customer=_context.Customers.ToList();
            var procustomers=_context.ProductCustomers.ToList();
            var products=_context.Products.ToList();
            var categoreys=_context.Categories.ToList();

            //LINQ => Join
            var multiTable=from c in customer
                           join pc in procustomers on c.Id equals pc.CustomerId
                           join p in products on pc.ProductId equals p.Id
                           join cat in categoreys on p.CategoryId equals cat.Id
                           select new JoinTables {Product=p,Customer=c,ProductCustomer=pc,Category=cat};


            return View(multiTable);
        
        }



        [HttpGet]
        public IActionResult Search()
        {
            var modelContext=_context.ProductCustomers.Include(p=>p.Customer).Include(p=>p.Product).ToList();
            return View(modelContext);
        }

        [HttpPost]
        public async Task<IActionResult> Search(DateTime? startDate, DateTime? endDate)
        {
            var modelContext = _context.ProductCustomers
                                .Include(p => p.Customer)
                                .Include(p => p.Product);

            if (startDate == null && endDate == null)
            {
                return View(await modelContext.ToListAsync());
            }
            else if (startDate == null && endDate != null)
            {
                var result = await modelContext
                    .Where(x => x.DateFrom.HasValue && x.DateFrom.Value.Date == endDate.Value.Date)
                    .ToListAsync();
                return View(result);
            }
            else if (startDate != null && endDate == null)
            {
                var result = await modelContext
                    .Where(x => x.DateFrom.HasValue && x.DateFrom.Value.Date == startDate.Value.Date)
                    .ToListAsync();
                return View(result);
            }
            else
            {
                var result = await modelContext
                    .Where(x => x.DateFrom.HasValue &&
                                x.DateFrom.Value.Date >= startDate.Value.Date &&
                                x.DateFrom.Value.Date <= endDate.Value.Date)
                    .ToListAsync();
                return View(result);
            }


        }



        [HttpGet]
        public IActionResult Report()
        {
            var customer = _context.Customers.ToList();
            var procustomers = _context.ProductCustomers.ToList();
            var products = _context.Products.ToList();
            var categoreys = _context.Categories.ToList();

            //LINQ => Join
            var multiTable = from c in customer
                             join pc in procustomers on c.Id equals pc.CustomerId
                             join p in products on pc.ProductId equals p.Id
                             join cat in categoreys on p.CategoryId equals cat.Id
                             select new JoinTables { Product = p, Customer = c, ProductCustomer = pc, Category = cat };


            var modelContext=_context.ProductCustomers.Include(p=>p.Customer).Include(p=>p.Product).ToList();
            ViewBag.TotalQuantity = modelContext.Sum(x => x.Quantity);
            ViewBag.TotalPrice = modelContext.Sum(x => x.Product.Price * x.Quantity);
            var model3 = Tuple.Create<IEnumerable<JoinTables>, IEnumerable<ProductCustomer>>(multiTable, modelContext);

            return View(model3);

        }


        [HttpPost]
        public async Task<IActionResult> Report(DateTime? startDate, DateTime? endDate)
        {
            var customer = _context.Customers.ToList();
            var procustomers = _context.ProductCustomers.ToList();
            var products = _context.Products.ToList();
            var categoreys = _context.Categories.ToList();

            //LINQ => Join
            var multiTable = from c in customer
                             join pc in procustomers on c.Id equals pc.CustomerId
                             join p in products on pc.ProductId equals p.Id
                             join cat in categoreys on p.CategoryId equals cat.Id
                             select new JoinTables { Product = p, Customer = c, ProductCustomer = pc, Category = cat };

            var modelContext = _context.ProductCustomers
                                           .Include(p => p.Customer)
                                           .Include(p => p.Product);

            if (startDate == null && endDate == null)
            {
                ViewBag.TotalQuantity = modelContext.Sum(x => x.Quantity);
                ViewBag.TotalPrice = modelContext.Sum(x => x.Product.Price * x.Quantity);
                var model3 = Tuple.Create<IEnumerable<JoinTables>, IEnumerable<ProductCustomer>>(multiTable,await modelContext.ToListAsync());

                return View(model3);
            }
            else if (startDate == null && endDate != null)
            {
                ViewBag.TotalQuantity = modelContext.Where(x => x.DateFrom.HasValue && x.DateFrom.Value.Date == endDate.Value.Date).Sum(x=>x.Quantity);
                ViewBag.TotalPrice= modelContext.Where(x => x.DateFrom.HasValue && x.DateFrom.Value.Date == endDate.Value.Date).Sum(x=>x.Product.Price *x.Quantity);
                var model3 = Tuple.Create<IEnumerable<JoinTables>, IEnumerable<ProductCustomer>>
                    (multiTable,await modelContext.Where(x=>x.DateFrom.HasValue && x.DateFrom.Value.Date == endDate.Value.Date).ToListAsync());
                return View(model3);

            }
            else if (startDate != null && endDate == null)
            {
                ViewBag.TotalQuantity = modelContext.Where(x => x.DateFrom.HasValue && x.DateFrom.Value.Date == startDate.Value.Date).Sum(x => x.Quantity);
                ViewBag.TotalPrice = modelContext.Where(x => x.DateFrom.HasValue && x.DateFrom.Value.Date == startDate.Value.Date).Sum(x => x.Product.Price * x.Quantity);
                var model3 = Tuple.Create<IEnumerable<JoinTables>, IEnumerable<ProductCustomer>>
                    (multiTable, await modelContext.Where(x => x.DateFrom.HasValue && x.DateFrom.Value.Date == startDate.Value.Date).ToListAsync());
                return View(model3);
            }
            else
            {
                ViewBag.TotalQuantity = modelContext.Where(x => x.DateFrom.HasValue &&
                x.DateFrom.Value.Date >= startDate.Value.Date && x.DateFrom.HasValue &&
                x.DateFrom.Value.Date <= endDate.Value.Date)
                    .Sum(x => x.Quantity);
               
                
                ViewBag.TotalPrice = modelContext.Where(x => x.DateFrom.HasValue && 
                x.DateFrom.Value.Date >= startDate.Value.Date && x.DateFrom.HasValue &&
                x.DateFrom.Value.Date <= endDate.Value.Date)
                    .Sum(x => x.Product.Price * x.Quantity);
              
                var model3 = Tuple.Create<IEnumerable<JoinTables>, IEnumerable<ProductCustomer>>
                    (multiTable, await modelContext.Where(x => x.DateFrom.HasValue && x.DateFrom.Value.Date >= startDate.Value.Date
                     && x.DateFrom.Value.Date <= endDate.Value.Date).ToListAsync());
                return View(model3);
            }



        }



    }
}
