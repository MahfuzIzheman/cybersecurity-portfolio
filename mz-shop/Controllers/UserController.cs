using _MZ_Shop.Models;
using Microsoft.AspNetCore.Mvc;

namespace _MZ_Shop.Controllers
{
    public class UserController : Controller
    {


        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
public IActionResult Register()
{
    return View();
}

[HttpPost]
public IActionResult Register(string username, string password)
{
    var user = new AddUser
    {
        Username = username,
        Password = password
    };

    _context.AddUsers.Add(user);
    _context.SaveChanges();

    return RedirectToAction("Login");
}



        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            var data = Request.Cookies["UserII"];
            if (data != null)
            {
                return RedirectToAction("Admin"); 
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(string UN, string PAS, string REM)
        {

            if (string.IsNullOrEmpty(UN) || string.IsNullOrEmpty(PAS))
            {
                ViewBag.Error = " إدخال اسم المستخدم وكلمة المرور.";
                return View();
            }

            {
                var adminAsUser = _context.Admins.FirstOrDefault(a => a.name == UN && a.password == PAS);
                if (adminAsUser != null)
                {
                    return RedirectToAction("Products", "User");
                }


                var user = _context.AddUsers.FirstOrDefault(u => u.Username == UN && u.Password == PAS);
                if (user != null)
                {
                    HttpContext.Session.SetInt32("UserId", user.Id);  
                    return RedirectToAction("Products", "User");
                }

                if (REM != null)
                    {
                        CookieOptions mm = new CookieOptions();
                        mm.Expires = DateTime.Now.AddDays(30);
                        Response.Cookies.Append("UserII", UN, mm);
                    }
                }
                ViewBag.Error = "Wrong credentials.";
                return View();
            }
        
  





public IActionResult Products()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Order()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Order(string name, string phone, string address, DateTime deliveryDate)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            Console.WriteLine("UserId from session: " + userId); 

            var order = new OrderInformation
            {
                FullName = name, 
                Phone = phone,
                Address = address,
                DeliveryDate = deliveryDate,
                AddUserId = userId.Value
            };

            _context.OrderInformations.Add(order);
            _context.SaveChanges();

            return RedirectToAction("Done");
        }
        public IActionResult Done()
        {
            return View();
        }


    }
}
