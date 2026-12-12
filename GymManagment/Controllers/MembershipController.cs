using GymManagment.Services.Interfaces;
using GymManagment.ViewModels.Membership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagment.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _membershipService.GetAllMembershipsAsync(ct));
        #endregion

        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View(new CreateMembershipViewModel { MemberId = memberId ?? 0, StartDate = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _membershipService.CreateMembershipAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Can not create the membership");
            }
            await PopulateDropDownAsync(ct);
            return View(model);
        }

        //Loading data required for the plans and members dropdown
        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct),
                "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct),
                "Id", "Name");
        }
        #endregion

        #region Cancel
        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(memberId, ct);
            if (result)
                TempData["SuccessMessage"] = "Membership cancelled";
            else
                TempData["ErrorMessage"] = "Can not cancel the membership";

            return RedirectToAction(nameof(Index));
        }
        #endregion

    }
}