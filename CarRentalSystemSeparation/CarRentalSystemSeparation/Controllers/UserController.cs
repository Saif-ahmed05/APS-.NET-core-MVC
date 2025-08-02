using CarRentalSystemSeparation.Enums;
using CarRentalSystemSeparation.Services.Interfaces;
using CarRentalSystemSeparation.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarRentalSystemSeparation.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        public IActionResult Index() => View(_service.GetAll());

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.RoleList = new SelectList(Enum.GetValues(typeof(UserRole)));
            return View();
        }

        [HttpPost]
        public IActionResult Create(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RoleList = new SelectList(Enum.GetValues(typeof(UserRole)));
                return View(model);
            }
            _service.Create(model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _service.GetById(id);
            ViewBag.RoleList = new SelectList(Enum.GetValues(typeof(UserRole)), user.Role);
            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RoleList = new SelectList(Enum.GetValues(typeof(UserRole)), model.Role);
                return View(model);
            }
            _service.Update(model);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
