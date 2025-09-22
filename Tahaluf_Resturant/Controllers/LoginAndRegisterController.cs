using Microsoft.AspNetCore.Mvc;
using Tahaluf_Resturant.Models;

namespace Tahaluf_Resturant.Controllers
{
    public class LoginAndRegisterController : Controller
    {
        private readonly ModelContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment; //Add this variable

        public LoginAndRegisterController(ModelContext context, IWebHostEnvironment webHostEnvironment /*declare parameter*/)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment; //dependency Injection
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([Bind("Id,Fname,Lname,ImageFile")] Customer customer,string userName,string password)
        {
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string fileName=Guid.NewGuid().ToString()+"_"+customer.ImageFile.FileName;
                string extension=Path.GetExtension(customer.ImageFile.FileName);
                customer.ImagePath=fileName;


                _context.Add(customer);
                await _context.SaveChangesAsync();


                UserLogin login=new UserLogin();
                login.RoleId = 1;
                login.Password=password;
                login.Username=userName;
                login.CustomerId=customer.Id;
                _context.Add(login);
                await _context.SaveChangesAsync();

                return RedirectToAction("Login","LoginAndRegister");

            }
            return View(customer);
        }

        [HttpPost]
        public IActionResult Login([Bind("Username,Password")] UserLogin userLogin)
        {
           var auth=_context.UserLogins.Where(x=>x.Username==userLogin.Username && 
           x.Password==userLogin.Password).SingleOrDefault();

            if (auth != null)
            {
                //Check from User Role:
                // 1 > User
                // 2 > Admin
                // 3 > Employee

                switch (auth.RoleId)
                {
                    case 1:
                        HttpContext.Session.SetInt32("CustomerId",(int)auth.CustomerId);
                        //HttpContext.Session.SetString("CustomerName", auth.Customer.Fname);
                        //HttpContext.Session.SetString("CustomerName", auth.Customer.ImagePath);
                        return RedirectToAction("Index","Products");
                    case 2:
                        HttpContext.Session.SetString("AdminName", auth.Username);
                        return RedirectToAction("Index", "Admin");
                    
                }

            }

            return View();  
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
            //HttpContext.Session.SetString("Name","Mutaz");
            //HttpContext.Session.SetInt32("Age", 31);

        }
    }
}
