using GymManagment.Entites;
using GymManagment.Repositories.Interfaces;
using GymManagment.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagment.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var plansViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Name = p.Name,
                IsActive = p.IsActive,
                Price = p.Price
            });
            return View(plansViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembership = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasCurrentMembership)
            {
                TempData["ErrorMessage"] = "This Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            var planViewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }

            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembership = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasCurrentMembership)
            {
                TempData["ErrorMessage"] = "This Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            plan.Description = UpdatedPlan.Description;
            plan.Price = UpdatedPlan.Price;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Fail to Update");
                return View(UpdatedPlan);
            }
        }
    }
}