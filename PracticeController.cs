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
        public IActionResult Index(Registration Registration)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Registration succesful";
                return View();
            }
            return View(Registration);
        }
    }
}
