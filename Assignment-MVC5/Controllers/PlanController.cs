using Assignment_MVC5.Services;
using Assignment_MVC5.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_MVC5.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public IActionResult Index()
        {
            var plans = _planService.GetAll();
            return View(plans);
        }

        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            ViewData["Title"] = "Edit Plan";
            ViewBag.MaxDays = 365;

            var plan = _planService.GetForEdit(id);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "This plan can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            ViewData["Title"] = "Edit Plan";
            ViewBag.MaxDays = 365;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = _planService.Update(id, model);
            if (result is null)
            {
                return NotFound();
            }

            if (result == false)
            {
                TempData["ErrorMessage"] = "This plan can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan updated";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            // Session 04: POST /Plan/ToggleStatus/3
            if (id <= 0)
            {
                return NotFound();
            }

            var error = _planService.ToggleStatus(id);
            if (error is not null)
            {
                TempData["ErrorMessage"] = error;
            }
            else
            {
                TempData["SuccessMessage"] = "Plan status updated";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
