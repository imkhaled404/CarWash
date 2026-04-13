using Microsoft.AspNetCore.Mvc;

namespace RajbariCarWash.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Detailing()
        {
            return View();
        }
    }
}
