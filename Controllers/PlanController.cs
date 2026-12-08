using GymSystem_01.Context;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Classes;
using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModel.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_01.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planVM = await planService.GetAllPlanAsync(ct);
                     
            return View(planVM);

        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planVM = await planService.GetPlanToUpdateAsync(id, ct);

            if(planVM is null)
            {
                TempData["ErrorMessage"] = "Plan not found or has active memberships.";
                return RedirectToAction(nameof(Index));
            }

            return View(planVM);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
        { 
            if(!ModelState.IsValid)
            {
                return View(plan);
            }

            var result = await planService.UpdatePlanAsync(id, plan, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Faild to update the plan");
                return View(plan);
            }

            
        }
        [HttpPost]
        public IActionResult ToggleStatus(int id , CancellationToken ct = default)
        {
            var result = planService.ToggleActivationAsync(id, ct).Result;
            if(result)
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            
            else
                TempData["ErrorMessage"] = "Failed to update plan status. It may have active memberships.";
            
            return RedirectToAction(nameof(Index));
        }


    }
}
