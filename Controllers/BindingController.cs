using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymApp.Models;

namespace GymApp.Controllers
{
    [Authorize]
    public class BindingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Simple(string name, int age)
        {
            if (age < 16)
                return Content($"{name} is too young to join the gym");

            return Content($"name = {name}, age = {age}");
        }

        [HttpGet]
        public IActionResult ById([FromRoute] int id)
        {
            return Content($"id = {id}");
        }

        [HttpGet]
        public IActionResult Mixed([FromRoute] int id, [FromQuery] string name)
        {
            return Content($"id (route) = {id}, name (query) = {name}");
        }

        [HttpPost]
        public IActionResult Create(Plan plan)
        {
            return View("Result", plan);
        }
    }
}
