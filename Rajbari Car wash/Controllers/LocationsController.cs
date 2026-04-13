using Microsoft.AspNetCore.Mvc;

namespace RajbariCarWash.Controllers
{
    public class LocationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
