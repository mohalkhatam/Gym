using Gym.Services.Interfaces;
using Gym.ViewModel.Member;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePhoto(int id, CancellationToken ct = default)
        {
            var success = await memberService.DeletePhotoAsync(id, ct);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success ? "Photo deleted." : "Photo not found.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Photo(int id, CancellationToken ct = default)
        {
            var photo = await memberService.GetPhotoAsync(id, ct);
            return photo is null ? NotFound() : Redirect(photo);
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMemberAsync(ct);
            return View(result);
        }
        public async Task <IActionResult> Details(int id,CancellationToken ct)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new MemberFormViewModel
            {
                DateOfBirth = DateOnly.FromDateTime(DateTime.Today.AddYears(-18))
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MemberFormViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await memberService.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member. Please try again later.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await memberService.GetMemberForEditAsync(id, ct);
            if (model is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MemberFormViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await memberService.UpdateMemberAsync(id, model, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Member could not be updated";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Member updated successfully";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var model = await memberService.GetMemberDetailsAsync(id, ct);
            if (model is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            TempData[result ? "SuccessMessage" : "ErrorMessage"] = result
                ? "Member deleted successfully"
                : "Member could not be deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}
