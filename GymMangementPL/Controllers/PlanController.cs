using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMangementPL.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<ActionResult> Index()
        {
            var plans = await _planService.GetAllPlans();
            return View(plans);
        }

        public async Task<ActionResult> Details(int id)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Plan ID.";
                return RedirectToAction(nameof(Index));
            }
            var plan = await _planService.GetPlanById(id);
            if(plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Plan ID.";
                return RedirectToAction(nameof(Index));
            }
            var plan = await _planService.GetPlanToUpdate(id);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan Cannot Be Updated.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        public async Task<ActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("WrongData" , "Check Data Validation");
                return View(updatedPlan);
            }

            var result = await _planService.UpdatePlan(id, updatedPlan);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed To Update Plan.";
                return View(updatedPlan);
            }

            TempData["SuccessMessage"] = "Plan Updated Successfully.";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<ActionResult> Activate([FromRoute] int id)
        {
            var result = await _planService.ToggleStatus(id);
            if(result)
                TempData["SuccessMessage"] = "Plan Status Changed Successfully.";
            else
                TempData["ErrorMessage"] = "Failed To Change Plan Status.";

            return RedirectToAction(nameof(Index));


        }






    }
}
