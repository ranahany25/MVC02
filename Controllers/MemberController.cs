using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Members;

namespace MVC02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService,IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }
        public async Task< IActionResult> Index(CancellationToken ct)
        {
            var Members = await _memberService.GetAllMemberAsync(ct);
            return View(Members);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "A Member With this Email or Phone Exists Or Is Not Old Enough");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.UpdateMemberDetailAsync(Id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No Changes Were Saved");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Details), new { Id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessgae"] = "Member Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Cannot Be Deleted ";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Picture(int id, CancellationToken ct)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo))
                return NotFound();

            var file = _attachmentService.GetFile(photo, "MembersPictures");
            if (file is null)
                return NotFound();

            return File(file.Value.FileStream, file.Value.ContentType);
        }
    }
}
