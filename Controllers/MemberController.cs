using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;

namespace MVC02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task< IActionResult> Index(CancellationToken ct)
        {
            var Members = await _memberService.GetAllMemberAsync(ct);
            return View(Members);
        }
    }
}
