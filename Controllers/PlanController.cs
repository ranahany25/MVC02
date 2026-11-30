using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Repositories.Classes;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Classes;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Plans;

namespace MVC02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlanController(IPlanService planService, IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
            _planService = planService;
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planService.GetAllPlanAsync();
            return View(plans);
        }

        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan is null )
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            };
            return View(plan);
        }
        #endregion
        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateViewModel updatedplan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedplan);
            
            var result = await _planService.UpdatePlanAsync(id,updatedplan,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Sucessfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed To Update");
                return View(updatedplan);
            }
        }
        #endregion
        #endregion

        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Change Plan Status";
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
