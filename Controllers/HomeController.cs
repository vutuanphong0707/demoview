using Microsoft.AspNetCore.Mvc;

namespace ProductLayoutMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}