using Gym.Context;
using Gym.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Gym.Classes;
using Microsoft.EntityFrameworkCore;
using Gym.Entities;
using Gym.ViewModel.Plan;
using Gym.Views.Plan;

namespace Gym.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly IMemberShipRepository memberRepo;

        public PlanController(IPlanRepository planRepo, IMemberShipRepository memberRepo)
        {
            this.planRepo = planRepo;
            this.memberRepo = memberRepo;
        }

        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();
            var planVM = plans.Select(P => new PlanViewModel
            {
                Id = P.Id,
                Name = P.Name,
                Price = P.Price,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive
            });
            return View(planVM);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var HasMembership = await memberRepo
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMembership)
            {
                return RedirectToAction(nameof(Index));
            }
            EditPlanViewModel PlanVm = new EditPlanViewModel
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };
            return View(PlanVm);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            var planDB = await planRepo.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var HasMembership = await memberRepo
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMembership)
            {
                return RedirectToAction(nameof(Index));
            }
            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;
            var result = await planRepo.UpdateAsync(ct);    
            if(result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(String.Empty, "Failed to update plan. please, try again later.");
            return View(plan);
        }
       
    }
}
