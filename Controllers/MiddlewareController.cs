using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymApp.Controllers
{
    [Authorize]
    public class MiddlewareController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
