using Microsoft.AspNetCore.Mvc;

namespace wed.Controllers
{
    public class HomeController : Controller
    {
      
        public IActionResult Index()
        {
           
            ViewBag.Name = HttpContext.Session.GetString("Name");
            ViewBag.Email = HttpContext.Session.GetString("Email");

            return View();
        }

        public IActionResult Profile()
        {
            
            ViewBag.Name = HttpContext.Session.GetString("Name");
            ViewBag.Email = HttpContext.Session.GetString("Email");

            return View();
        }

       
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(IFormCollection form)
        {
            
            if (form["Password"] != form["ConfirmPassword"])
            {
                ViewBag.Error = "Password does not match";
                return View();
            }

           
            HttpContext.Session.SetString("Name", form["Name"]);
            HttpContext.Session.SetString("Email", form["Email"]);
            HttpContext.Session.SetString("Password", form["Password"]);

            return RedirectToAction("Login");
        }

       
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(IFormCollection form)
        {
            
            if (form["Email"] == HttpContext.Session.GetString("Email") &&
                form["Password"] == HttpContext.Session.GetString("Password"))
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Email or Password is incorrect";
            return View();
        }
    }
}
