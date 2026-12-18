using GymApp.Data;
using GymApp.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymApp.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        public IActionResult Index()
        {
            var plans = GymData.Plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });

            return View(plans);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var plan = GymData.Plans.FirstOrDefault(p => p.Id == id);

            if (plan == null)
                return NotFound();

            if (!plan.IsActive)
            {
                TempData["ErrorMessage"] = "Activate the plan first to edit it";
                return RedirectToAction("Index");
            }

            var model = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(int id, UpdatePlanViewModel model)
        {
            var plan = GymData.Plans.FirstOrDefault(p => p.Id == id);

            if (plan == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;

            TempData["SuccessMessage"] = "Plan updated";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ToggleStatus(int id)
        {
            var plan = GymData.Plans.FirstOrDefault(p => p.Id == id);

            if (plan == null)
                return NotFound();

            if (plan.IsActive && GymData.Memberships.Any(m => m.PlanId == id && m.Status != "Expired"))
            {
                TempData["ErrorMessage"] = "This plan has running memberships, so it can't be deactivated";
                return RedirectToAction("Index");
            }

            plan.IsActive = !plan.IsActive;

            TempData["SuccessMessage"] = plan.IsActive ? "Plan activated" : "Plan deactivated";
            return RedirectToAction("Index");
        }
    }
}
