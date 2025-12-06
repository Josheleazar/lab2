using joshapp.Models;
using Microsoft.AspNetCore.Mvc;

namespace joshapp.Controllers
{
    public class PracticeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

       [HttpPost]
       public IActionResult Index(Registration registration)
       {
        if(ModelState.IsValid)
        {
            ViewBag.Message = "Registration successful!"
            return View();
        }
        return View(registration);
       }
    }
}
