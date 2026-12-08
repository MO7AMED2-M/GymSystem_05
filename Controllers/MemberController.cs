using GymSystem_01.Services.Classes;
using GymSystem_01.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;

namespace GymSystem_01.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService )
        {
            this.memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await memberService.GetMemberDetailsAsync(id, ct);
            if (member is null) return NotFound();

            return View(member);
        }
    }
}
