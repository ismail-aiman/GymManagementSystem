using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(
            IMemberService memberService,
            IAttachmentService attachmentService
            )
        {
            this._memberService = memberService;
            this._attachmentService = attachmentService;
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
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default) 
        {
            var member= await _memberService.GetMemberToUpdateAsync(id,ct);
            if (member == null) 
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }

            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel updateMember,CancellationToken ct = default) 
        {
            if (!ModelState.IsValid) return View(updateMember);

            var result = await _memberService.UpdateMemberAsync(id,updateMember,ct);
            if (!result) 
            {
                ModelState.AddModelError(string.Empty, "Failed to update member.");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction("Details", new {id = id});
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct = default) 
        {
            var memberViewModel = await _memberService.GetMemberDetailsAsync(id,ct);
            if (memberViewModel == null) 
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(memberViewModel);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmedAsync(int id, CancellationToken ct = default) 
        {
            var result = await _memberService.DeleteMemberAsync(id,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully.";
                
            }
            else 
            {
                TempData["ErrorMessage"] = "Failed to delete member. The member may have an active membership.";
                
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct = default) 
        {
            var photo = await _memberService.GetMemberPhotoAsync(id,ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
            var file = _attachmentService.GetFile(photo, "MembersPictures");
            if (file is null) return NotFound();
            return File(file.Value.Stream, file.Value.ContentType);
        }
    }
}
