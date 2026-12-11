using Gym.Context;
using Gym.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Gym.Classes;
using Microsoft.EntityFrameworkCore;
using Gym.Entities;
using Gym.ViewModel.Plan;
using Gym.Views.Plan;
using Gym.Services.Interfaces;

namespace Gym.Controllers
{
    public class PlanController : Controller
    {
       
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }

        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var planVM = await planService.GetAllPlanAsync(ct);
            return View(planVM);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var PlanVm = await planService.GetPlanToUpdateAsync(id, ct);
            if(PlanVm is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(PlanVm);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            var result = await planService.UpdatePlanAsync(id,plan,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Update SuccessFully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(String.Empty, "Failed to update plan. please, try again later.");
                return View(plan);
            }
        }
       public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct) {
            var result = await planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status changed successfully";
            }
            else
                TempData["ErrorMessage"] = "Falied to change plan staus";
            return RedirectToAction(nameof(Index));
       }
    }
}
