using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {

        private readonly IPlanService _planService;

        public PlansController(
            IPlanService planService
            )
        {

            this._planService = planService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planViewModels = await _planService.GetAllPlansAsync(ct);
            return View(planViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> Edit (int id,CancellationToken ct = default) 
        {
            var planViewModel = await _planService.GetPlanToUpdateAsync(id, ct);
            if (planViewModel == null)
            {
                //TODO: show error message
                TempData["ErrorMessage"] = "Plan not found or is inactive.";
                return RedirectToAction(nameof(Index));
            }

            return View(planViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> EditAsync(EditPlanViewModel plan,int id, CancellationToken ct = default) 
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }
            var result = await _planService.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                //TODO: Show success message
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else 
            {
                ModelState.AddModelError(string.Empty, "Failed to edit plan. It may be inactive or has active memberships.");
                return View(plan);
            }

            return View(plan);
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct = default) 
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            }
            else 
            {
                TempData["ErrorMessage"] = "Failed to update plan status. It may have active memberships.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
