using Gym.Entities;
using Gym.Services.Interfaces;
using Gym.ViewModel.Membership;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Controllers;

public class MembershipController : Controller
{
    private readonly IMembershipService membershipService;

    public MembershipController(IMembershipService membershipService)
    {
        this.membershipService = membershipService;
    }

    public async Task<IActionResult> Analytics(CancellationToken cancellationToken = default)
        => View(await membershipService.GetAnalyticsAsync(cancellationToken));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken = default)
    {
        var success = await membershipService.CancelMembershipAsync(id, cancellationToken);
        TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
            ? "Membership cancelled successfully."
            : "Membership could not be cancelled.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var model = await membershipService.GetAllMembershipsAsync(cancellationToken);

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(
        int? memberId = null,
        CancellationToken cancellationToken = default)
    {
        var model = await membershipService.GetCreateModelAsync(memberId, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        MembershipCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            await membershipService.PopulateCreateOptionsAsync(model, cancellationToken);
            return View(model);
        }

        var error = await membershipService.CreateMembershipAsync(model, cancellationToken);
        if (error is not null)
        {
            ModelState.AddModelError(string.Empty, error);
            await membershipService.PopulateCreateOptionsAsync(model, cancellationToken);
            return View(model);
        }

        TempData["SuccessMessage"] = "Membership created successfully.";
        return RedirectToAction(nameof(Index));
    }
}
