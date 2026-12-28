using Assignment_MVC5.Services;
using Assignment_MVC5.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_MVC5.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public IActionResult Index()
        {
            return View(_membershipService.GetAll());
        }

        public IActionResult Create(int? memberId)
        {
            SetLists(memberId);
            return View(new CreateMemberShipViewModel
            {
                MemberId = memberId ?? 0,
                StartDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateMemberShipViewModel model)
        {
            if (!ModelState.IsValid)
            {
                SetLists(model.MemberId);
                return View(model);
            }

            var error = _membershipService.Create(model);
            if (error is not null)
            {
                ModelState.AddModelError("", error);
                SetLists(model.MemberId);
                return View(model);
            }

            TempData["SuccessMessage"] = "Membership created";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int memberId)
        {
            var error = _membershipService.Cancel(memberId);
            if (error is not null)
            {
                TempData["ErrorMessage"] = error;
            }
            else
            {
                TempData["SuccessMessage"] = "Membership cancelled";
            }

            return RedirectToAction(nameof(Index));
        }

        private void SetLists(int? memberId)
        {
            ViewBag.Members = _membershipService.GetMembersWithoutCurrentMembership(memberId);
            ViewBag.Plans = _membershipService.GetActivePlans();
        }
    }
}

