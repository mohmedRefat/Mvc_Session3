using GymApp.Data;
using GymApp.Models;
using GymApp.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymApp.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        public IActionResult Index()
        {
            var trainers = GymData.Trainers.Select(t => ToViewModel(t));
            return View(trainers);
        }

        public IActionResult Details(int id)
        {
            var trainer = GymData.Trainers.FirstOrDefault(t => t.Id == id);

            if (trainer == null)
                return NotFound();

            return View(ToViewModel(trainer));
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (GymData.Trainers.Any(t => t.Email.ToLower() == model.Email.ToLower()))
            {
                ModelState.AddModelError("Email", "This email is already used");
                return View(model);
            }

            if (GymData.Trainers.Any(t => t.Phone == model.Phone))
            {
                ModelState.AddModelError("Phone", "This phone is already used");
                return View(model);
            }

            var trainer = new Trainer()
            {
                Id = GymData.NextId(GymData.Trainers.Select(t => t.Id)),
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                BuildingNumber = model.BuildingNumber,
                City = model.City,
                Street = model.Street,
                Specialties = model.Specialties,
                HireDate = DateTime.Now
            };

            GymData.Trainers.Add(trainer);

            TempData["SuccessMessage"] = "Trainer added";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var trainer = GymData.Trainers.FirstOrDefault(t => t.Id == id);

            if (trainer == null)
                return NotFound();

            var model = new TrainerToUpdateViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                BuildingNumber = trainer.BuildingNumber,
                City = trainer.City,
                Street = trainer.Street,
                Specialties = trainer.Specialties
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(int id, TrainerToUpdateViewModel model)
        {
            var trainer = GymData.Trainers.FirstOrDefault(t => t.Id == id);

            if (trainer == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            if (GymData.Trainers.Any(t => t.Id != id && t.Email.ToLower() == model.Email.ToLower()))
            {
                ModelState.AddModelError("Email", "This email is already used");
                return View(model);
            }

            if (GymData.Trainers.Any(t => t.Id != id && t.Phone == model.Phone))
            {
                ModelState.AddModelError("Phone", "This phone is already used");
                return View(model);
            }

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.BuildingNumber = model.BuildingNumber;
            trainer.City = model.City;
            trainer.Street = model.Street;
            trainer.Specialties = model.Specialties;

            TempData["SuccessMessage"] = "Trainer updated";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var trainer = GymData.Trainers.FirstOrDefault(t => t.Id == id);

            if (trainer == null)
                return NotFound();

            return View(ToViewModel(trainer));
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var trainer = GymData.Trainers.FirstOrDefault(t => t.Id == id);

            if (trainer == null)
                return NotFound();

            if (GymData.Sessions.Any(s => s.TrainerId == id && s.Status != "Completed"))
            {
                TempData["ErrorMessage"] = "This trainer still has sessions, delete them first";
                return RedirectToAction("Index");
            }

            GymData.Trainers.Remove(trainer);

            TempData["SuccessMessage"] = "Trainer deleted";
            return RedirectToAction("Index");
        }

        private TrainerViewModel ToViewModel(Trainer trainer)
        {
            return new TrainerViewModel()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth.ToString("d MMM yyyy"),
                Gender = trainer.Gender.ToString(),
                Address = $"{trainer.BuildingNumber}, {trainer.Street}, {trainer.City}",
                Specialties = trainer.Specialties.ToString(),
                HireDate = trainer.HireDate
            };
        }
    }
}
