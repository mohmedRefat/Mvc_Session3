using GymApp.Data;
using GymApp.Models;
using GymApp.ViewModels.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymApp.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        public IActionResult Index()
        {
            var memberships = GymData.Memberships
                .OrderByDescending(m => m.StartDate)
                .Select(m => new MembershipViewModel()
                {
                    MemberId = m.MemberId,
                    MemberName = GymData.Members.First(x => x.Id == m.MemberId).Name,
                    PlanName = GymData.Plans.First(p => p.Id == m.PlanId).Name,
                    StartDate = m.StartDate,
                    EndDate = m.EndDate,
                    Status = m.Status
                });

            return View(memberships);
        }

        [HttpGet]
        public IActionResult Create(int memberId)
        {
            FillLists();

            var model = new CreateMemberShipViewModel() { MemberId = memberId, StartDate = DateTime.Today };
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(CreateMemberShipViewModel model)
        {
            var startDate = model.StartDate ?? DateTime.Today;

            if (startDate.Date < DateTime.Today)
                ModelState.AddModelError("StartDate", "Start date can't be in the past");

            var plan = GymData.Plans.FirstOrDefault(p => p.Id == model.PlanId && p.IsActive);

            if (ModelState.IsValid && plan == null)
                ModelState.AddModelError("PlanId", "This plan is not available");

            if (ModelState.IsValid && GymData.Memberships.Any(m => m.MemberId == model.MemberId && m.Status != "Expired"))
                ModelState.AddModelError("MemberId", "This member already has a membership");

            if (!ModelState.IsValid)
            {
                FillLists();
                return View(model);
            }

            var membership = new Membership()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate.Date,
                EndDate = startDate.Date.AddDays(plan!.DurationDays)
            };

            GymData.Memberships.Add(membership);

            TempData["SuccessMessage"] = "Membership created";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Cancel(int memberId)
        {
            var membership = GymData.Memberships.FirstOrDefault(m => m.MemberId == memberId && m.Status != "Expired");

            if (membership == null)
            {
                TempData["ErrorMessage"] = "No running membership for this member";
                return RedirectToAction("Index");
            }

            GymData.Memberships.Remove(membership);

            TempData["SuccessMessage"] = "Membership cancelled";
            return RedirectToAction("Index");
        }

        private void FillLists()
        {
            var members = GymData.Members
                .Where(m => !GymData.Memberships.Any(x => x.MemberId == m.Id && x.Status != "Expired"))
                .Select(m => new MemberSelectListViewModel() { Id = m.Id, Name = m.Name });

            var plans = GymData.Plans
                .Where(p => p.IsActive)
                .Select(p => new PlanSelectListViewModel() { Id = p.Id, Name = p.Name });

            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.Plans = new SelectList(plans, "Id", "Name");
        }
    }
}
