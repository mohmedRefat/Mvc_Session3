using GymApp.Data;
using GymApp.Models;
using GymApp.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymApp.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        public IActionResult Index()
        {
            var members = GymData.Members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });

            return View(members);
        }

        public IActionResult Details(int id)
        {
            var model = GetDetails(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (GymData.Members.Any(m => m.Email.ToLower() == model.Email.ToLower()))
            {
                ModelState.AddModelError("Email", "This email is already used");
                return View(model);
            }

            if (GymData.Members.Any(m => m.Phone == model.Phone))
            {
                ModelState.AddModelError("Phone", "This phone is already used");
                return View(model);
            }

            var stream = new MemoryStream();
            model.PhotoFile.CopyTo(stream);

            var member = new Member()
            {
                Id = GymData.NextId(GymData.Members.Select(m => m.Id)),
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                BuildingNumber = model.BuildingNumber,
                City = model.City,
                Street = model.Street,
                Photo = stream.ToArray()
            };

            GymData.Members.Add(member);

            TempData["SuccessMessage"] = "Member added";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var member = GymData.Members.FirstOrDefault(m => m.Id == id);

            if (member == null)
                return NotFound();

            var model = new UpdateMemberViewModel()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.BuildingNumber,
                City = member.City,
                Street = member.Street
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(int id, UpdateMemberViewModel model)
        {
            var member = GymData.Members.FirstOrDefault(m => m.Id == id);

            if (member == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            if (GymData.Members.Any(m => m.Id != id && m.Email.ToLower() == model.Email.ToLower()))
            {
                ModelState.AddModelError("Email", "This email is already used");
                return View(model);
            }

            if (GymData.Members.Any(m => m.Id != id && m.Phone == model.Phone))
            {
                ModelState.AddModelError("Phone", "This phone is already used");
                return View(model);
            }

            member.Email = model.Email;
            member.Phone = model.Phone;
            member.BuildingNumber = model.BuildingNumber;
            member.City = model.City;
            member.Street = model.Street;

            TempData["SuccessMessage"] = "Member updated";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var model = GetDetails(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var member = GymData.Members.FirstOrDefault(m => m.Id == id);

            if (member == null)
                return NotFound();

            if (GymData.Memberships.Any(m => m.MemberId == id && m.Status != "Expired"))
            {
                TempData["ErrorMessage"] = "This member still has a membership, cancel it first";
                return RedirectToAction("Index");
            }

            GymData.Memberships.RemoveAll(m => m.MemberId == id);
            GymData.Members.Remove(member);

            TempData["SuccessMessage"] = "Member deleted";
            return RedirectToAction("Index");
        }

        public IActionResult Picture(int id)
        {
            var member = GymData.Members.FirstOrDefault(m => m.Id == id);

            if (member == null || member.Photo == null)
                return Redirect("~/images/default-avatar.png");

            return File(member.Photo, "image/jpeg");
        }

        private MemberDetailsViewModel? GetDetails(int id)
        {
            var member = GymData.Members.FirstOrDefault(m => m.Id == id);

            if (member == null)
                return null;

            var model = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("d MMM yyyy"),
                Address = $"{member.BuildingNumber}, {member.Street}, {member.City}"
            };

            var membership = GymData.Memberships.FirstOrDefault(m => m.MemberId == id && m.Status != "Expired");

            if (membership != null)
            {
                var plan = GymData.Plans.First(p => p.Id == membership.PlanId);

                model.PlanName = plan.Name;
                model.MembershipStatus = membership.Status;
                model.MembershipStartDate = membership.StartDate.ToString("d MMM yyyy");
                model.MembershipEndDate = membership.EndDate.ToString("d MMM yyyy");
            }

            return model;
        }
    }
}
