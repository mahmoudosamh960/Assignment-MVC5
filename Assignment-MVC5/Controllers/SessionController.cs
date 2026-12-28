using Assignment_MVC5.Services;
using Assignment_MVC5.ViewModels.Sessions;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_MVC5.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public IActionResult Index()
        {
            return View(_sessionService.GetAll());
        }

        public IActionResult Details(int id)
        {
            var session = _sessionService.GetById(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        public IActionResult Create()
        {
            ViewBag.Trainers = _sessionService.GetTrainers();
            return View(new SessionFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SessionFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Trainers = _sessionService.GetTrainers();
                return View(model);
            }

            var error = _sessionService.Create(model);
            if (error is not null)
            {
                ModelState.AddModelError("", error);
                ViewBag.Trainers = _sessionService.GetTrainers();
                return View(model);
            }

            TempData["SuccessMessage"] = "Session scheduled";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var session = _sessionService.GetForEdit(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be edited.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Trainers = _sessionService.GetTrainers();
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, SessionFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Trainers = _sessionService.GetTrainers();
                return View(model);
            }

            var error = _sessionService.Update(id, model);
            if (error is not null)
            {
                ModelState.AddModelError("", error);
                ViewBag.Trainers = _sessionService.GetTrainers();
                return View(model);
            }

            TempData["SuccessMessage"] = "Session updated";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var session = _sessionService.GetById(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var error = _sessionService.Delete(id);
            if (error is not null)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Session deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}

