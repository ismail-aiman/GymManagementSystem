using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            this._memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id,CancellationToken ct = default) 
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if (result == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(result);
        }
        [HttpGet]
        public IActionResult Create(CancellationToken ct = default) 
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMember, CancellationToken ct = default) 
        {
            if (!ModelState.IsValid) 
            {
                return View(createMember);
            }
            var result = await _memberService.CreateMemberAsync(createMember, ct);
            if (!result) 
            {
                ModelState.AddModelError(string.Empty,"Failed to create member.");
                return View(createMember);
            }
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction("Index");
        }

    }
}
