using Assignment_MVC5.Services;
using Assignment_MVC5.ViewModels.Trainers;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_MVC5.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public IActionResult Index()
        {
            return View(_trainerService.GetAll());
        }

        public IActionResult Details(int id)
        {
            var trainer = _trainerService.GetDetails(id);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        public IActionResult Create()
        {
            return View(new CreateTrainerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = _trainerService.Create(model);
            if (error is not null)
            {
                ModelState.AddModelError("", error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer created";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var trainer = _trainerService.GetForEdit(id);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TrainerToUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = _trainerService.Update(id, model);
            if (error is not null)
            {
                ModelState.AddModelError("", error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer updated";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var trainer = _trainerService.GetDetails(id);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var error = _trainerService.Delete(id);
            if (error is not null)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Trainer deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}

