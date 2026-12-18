using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            this._membershipService = membershipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default) 
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct = default) 
        {
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownMenuAsync(ct),"Id","Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownMenuAsync(ct),"Id","Name");

            return View(new CreateMembershipViewModel() { MemberId = memberId ?? 0, StartDate = DateTime.Today });
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel createMembership,CancellationToken ct = default) 
        {
            if (ModelState.IsValid) 
            {
                var result = await _membershipService.CreateMembershipAsync(createMembership, ct);
                if (result) 
                {
                    TempData["SuccessMessage"]="Membership created successfully.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty,"Failed to create membership.");
            }
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownMenuAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownMenuAsync(ct), "Id", "Name");
            return View(createMembership);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct = default) 
        {
            var result = await _membershipService.CancelMembershipAsync(id,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership cancelled successfully.";
            }
            else 
            {
                TempData["ErrorMessage"] = "Failed to cancel membership.";
            }
            return RedirectToAction("Index");
        }
    }
}
