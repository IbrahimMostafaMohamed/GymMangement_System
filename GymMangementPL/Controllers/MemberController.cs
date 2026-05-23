using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMangementPL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<ActionResult> Index()
        {
            var members = await _memberService.GetAllMembersAsync();

            return View(members);
        }


        public async Task<ActionResult> MemberDetails(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));

            var member = await _memberService.GetMemberByIdAsync(id);
            if (member is null)
                return RedirectToAction(nameof(Index));

            return View(member);
        }


        public async Task<ActionResult> HealthRecordDetails(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));
            var healthRecord = await _memberService.GetMemberHealthRecordDetailsByIdAsync(id);
            if (healthRecord == null)
                return RedirectToAction(nameof(Index));

            return View(healthRecord);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> CreateMember(CreateMemberViewModel CreatedMember)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data And Missing Fields");
                return View(viewName: nameof(Create), CreatedMember);
            }

            bool Result = await _memberService.CreateMemberAsync(CreatedMember);
            if (Result)
                TempData["SuccessMessage"] = "Member Created Successfully";

            else
                TempData["ErrorMessage"] = "Failed To Create Member , Check Email And Phone";


            return RedirectToAction(nameof(Index));
        }

        // Member/MemberEdit/10
        [HttpGet]
        public async Task<ActionResult> MemberEdit(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));
            var member = await _memberService.GetMemberToUpdateByIdAsync(id);
            if (member is null)
                return RedirectToAction(nameof(Index));

            return View(member);
        }

        [HttpPost]
        public async Task<ActionResult> MemberEdit([FromRoute] int id, MemberToUpdateViewModel MemberToEdit)
        {
            if (!ModelState.IsValid)
                return View(MemberToEdit);

            var Result = await _memberService.UpdateMemberDetails(id, MemberToEdit);
            if (Result)
                TempData["SuccessMessage"] = "Member Updated Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Update Member";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<ActionResult> Delete(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));
            var member = await _memberService.GetMemberByIdAsync(id);
            if (member == null)
                return RedirectToAction(nameof(Index));

            ViewBag.MemberId = id;
            ViewBag.MemberName = member.Name;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> DeleteConfirmed([FromForm] int id)
        {

            var Result = await _memberService.RemoveMemberAsync(id);
            if (Result)
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Delete Member";
            return RedirectToAction(nameof(Index));

        }
    }
}
