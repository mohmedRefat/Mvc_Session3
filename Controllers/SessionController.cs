using GymApp.Data;
using GymApp.Models;
using GymApp.ViewModels.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymApp.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        public IActionResult Index()
        {
            var sessions = GymData.Sessions
                .OrderBy(s => s.StartDate)
                .Select(s => ToViewModel(s));

            return View(sessions);
        }

        public IActionResult Details(int id)
        {
            var session = GymData.Sessions.FirstOrDefault(s => s.Id == id);

            if (session == null)
                return NotFound();

            return View(ToViewModel(session));
        }

        [HttpGet]
        public IActionResult Create()
        {
            FillTrainers();

            var model = new CreateSessionViewModel()
            {
                Capacity = 10,
                StartDate = DateTime.Today.AddDays(1).AddHours(9),
                EndDate = DateTime.Today.AddDays(1).AddHours(10)
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Create(CreateSessionViewModel model)
        {
            CheckRules(model.TrainerId, model.StartDate, model.EndDate, 0);

            if (!ModelState.IsValid)
            {
                FillTrainers();
                return View(model);
            }

            var session = new GymSession()
            {
                Id = GymData.NextId(GymData.Sessions.Select(s => s.Id)),
                Description = model.Description,
                TrainerId = model.TrainerId,
                Capacity = model.Capacity,
                StartDate = model.StartDate,
                EndDate = model.EndDate
            };

            GymData.Sessions.Add(session);

            TempData["SuccessMessage"] = "Session scheduled";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var session = GymData.Sessions.FirstOrDefault(s => s.Id == id);

            if (session == null)
                return NotFound();

            if (session.Status != "Upcoming")
                return RedirectToAction("Details", new { id });

            FillTrainers();

            var model = new UpdateSessionViewModel()
            {
                Description = session.Description,
                TrainerId = session.TrainerId,
                StartDate = session.StartDate,
                EndDate = session.EndDate
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(int id, UpdateSessionViewModel model)
        {
            var session = GymData.Sessions.FirstOrDefault(s => s.Id == id);

            if (session == null)
                return NotFound();

            if (session.Status != "Upcoming")
                return RedirectToAction("Details", new { id });

            CheckRules(model.TrainerId, model.StartDate, model.EndDate, id);

            if (!ModelState.IsValid)
            {
                FillTrainers();
                return View(model);
            }

            session.Description = model.Description;
            session.TrainerId = model.TrainerId;
            session.StartDate = model.StartDate;
            session.EndDate = model.EndDate;

            TempData["SuccessMessage"] = "Session updated";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var session = GymData.Sessions.FirstOrDefault(s => s.Id == id);

            if (session == null)
                return NotFound();

            return View(ToViewModel(session));
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var session = GymData.Sessions.FirstOrDefault(s => s.Id == id);

            if (session == null)
                return NotFound();

            if (session.Status != "Upcoming")
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be deleted";
                return RedirectToAction("Index");
            }

            GymData.Sessions.Remove(session);

            TempData["SuccessMessage"] = "Session deleted";
            return RedirectToAction("Index");
        }

        private void CheckRules(int trainerId, DateTime start, DateTime end, int sessionId)
        {
            if (start <= DateTime.Now)
                ModelState.AddModelError("StartDate", "Start must be in the future");

            if (end <= start)
                ModelState.AddModelError("EndDate", "End must be after start");

            if (!GymData.Trainers.Any(t => t.Id == trainerId))
                return;

            var busy = GymData.Sessions.Any(s => s.Id != sessionId && s.TrainerId == trainerId && s.StartDate < end && start < s.EndDate);

            if (busy)
                ModelState.AddModelError("TrainerId", "This trainer already has a session at that time");
        }

        private void FillTrainers()
        {
            ViewBag.Trainers = new SelectList(GymData.Trainers, "Id", "Name");
        }

        private SessionViewModel ToViewModel(GymSession session)
        {
            return new SessionViewModel()
            {
                Id = session.Id,
                Description = session.Description,
                TrainerName = GymData.Trainers.First(t => t.Id == session.TrainerId).Name,
                Capacity = session.Capacity,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                Status = session.Status
            };
        }
    }
}
