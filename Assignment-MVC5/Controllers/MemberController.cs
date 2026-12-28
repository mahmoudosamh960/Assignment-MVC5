using Assignment_MVC5.Services;
using Assignment_MVC5.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_MVC5.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;
        private readonly IWebHostEnvironment _environment;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService, IWebHostEnvironment environment)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
            _environment = environment;
        }

        public IActionResult Index()
        {
            return View(_memberService.GetAll());
        }

        public IActionResult Picture(int id)
        {
            var photo = _memberService.GetPhotoName(id);
            var file = _attachmentService.GetFile(photo, "members");
            if (file is null)
            {
                var fallback = Path.Combine(_environment.WebRootPath, "images", "default-avatar.png");
                return PhysicalFile(fallback, "image/png");
            }

            return File(file.Value.Stream, file.Value.ContentType);
        }

        public IActionResult Details(int id)
        {
            var member = _memberService.GetMemberDetails(id);
            if (member is null)
            {
                // Session 04: member is null → RedirectToAction Index with error message
                TempData["ErrorMessage"] = "Member was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        public IActionResult Create()
        {
            return View(new CreateMemberViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = await _memberService.CreateAsync(model);
            if (error is not null)
            {
                ModelState.AddModelError("", error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var member = _memberService.GetForEdit(id);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UpdateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = _memberService.Update(id, model);
            if (error is not null)
            {
                ModelState.AddModelError("", error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var member = _memberService.GetMemberDetails(id);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var error = _memberService.Delete(id);
            if (error is not null)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Member deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}
