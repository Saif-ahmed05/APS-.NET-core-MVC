using Microsoft.AspNetCore.Mvc;

namespace CarRentalSystemSeparation.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
