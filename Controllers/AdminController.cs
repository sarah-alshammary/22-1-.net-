using Microsoft.AspNetCore.Mvc;

namespace wed.Controllers
{
    public class AdminController : Controller
    {
        
        public IActionResult Dashboard()
        {
            return View();
        }

       
        [HttpGet]
        public IActionResult EditProfile()
        {
           
            ViewBag.Name = HttpContext.Session.GetString("Name");
            ViewBag.Email = HttpContext.Session.GetString("Email");

            return View();
        }

        [HttpPost]
        public IActionResult EditProfile(IFormCollection form)
        {
            
            HttpContext.Session.SetString("Name", form["Name"]);
            HttpContext.Session.SetString("Email", form["Email"]);

            
            return RedirectToAction("Profile", "Home");
        }
    }
}
