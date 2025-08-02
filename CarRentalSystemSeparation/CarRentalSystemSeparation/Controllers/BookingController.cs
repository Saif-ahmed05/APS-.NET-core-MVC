using Microsoft.AspNetCore.Mvc;

namespace CarRentalSystemSeparation.Controllers
{
    public class BookingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
