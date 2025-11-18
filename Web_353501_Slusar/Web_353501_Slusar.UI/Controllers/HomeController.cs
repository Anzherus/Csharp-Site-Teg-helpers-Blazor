using Microsoft.AspNetCore.Mvc;

namespace Web_353501_Slusar.UI.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string? login, string? password, string? checkbox1, string? checkbox2, string? radio)
        {
            // Normally you'd process the submitted data here.
            ViewBag.Submitted = true;
            ViewBag.Login = login;
            return View();
        }
    }
}


