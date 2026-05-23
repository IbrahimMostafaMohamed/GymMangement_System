using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymMangementBLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangementPL.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public IActionResult Index()
        {
            var sessions = _sessionService.GetAllSessions();
            return View(sessions);
        }

        public ActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid session ID.";
                return RedirectToAction(nameof(Index));
            }
            var session = _sessionService.GetSessionById(id);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }
        [HttpGet]
        public async Task<ActionResult> Create()
        {
            await LoadDropDownsForCategories();
            await LoadDropDownsForTrainers();
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateSessionViewModel CreatedSession)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDownsForCategories();
                await LoadDropDownsForTrainers();
                return View(CreatedSession);
            }

            var result = await _sessionService.CreateSession(CreatedSession);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Create Session";
                await LoadDropDownsForCategories();
                await LoadDropDownsForTrainers();
                return View(CreatedSession);
            }
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction(nameof(Index));
            }
            var session  = await _sessionService.GetSessionToUpdate(id);
            if(session is null)
            {
                TempData["ErrorMessage"] = "Session Can Not Be Updated";
                return RedirectToAction(nameof(Index));
            }
            await LoadDropDownsForTrainers();
            return View(session);
        }
        [HttpPost]
        public async Task<ActionResult> Edit([FromRoute]int id , UpdateSessionViewModel UpdatedSession)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDownsForTrainers();
                return View(UpdatedSession);
            }
            var result = await _sessionService.UpdateSession(UpdatedSession , id);

            if (result)
            {
                TempData["SuccessMessage"] = "Session Updated Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Update Session";
            }
            return RedirectToAction(nameof(Index));

        }


        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id of Session Not be Zero Or Negative";
                return RedirectToAction(nameof(Index));
            }
            var Session =  _sessionService.GetSessionById(id);
            if (Session == null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.SessionId = id;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromForm] int id)
        {
            var Result =await _sessionService.RemoveSession(id);
            if (Result)
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Session Failed To Delete";
            return RedirectToAction(nameof(Index));

        }

        #region Helper Methods
        private async Task LoadDropDownsForCategories()
        {
            var Categories = await _sessionService.GetAllCategoriesForDropDown();
            ViewBag.Categories = new SelectList(Categories, "Id", "Name");
        }

        private async Task LoadDropDownsForTrainers()
        {
            var Trainers = await _sessionService.GetAllTrainersForDropDown();
            ViewBag.Trainers = new SelectList(Trainers, "Id", "Name");
        }


        #endregion
    }
}
