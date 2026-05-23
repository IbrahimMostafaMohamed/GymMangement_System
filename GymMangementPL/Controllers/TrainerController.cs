using AutoMapper;
using GymMangementBLL.Services.Classes;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.MemberViewModels;
using GymMangementBLL.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMangementPL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService, IMapper mapper)
        {
            _trainerService = trainerService;
        }


        public async Task<ActionResult> Index()
        {
            var trainers = await _trainerService.GetAllTrainerAsync();

            return View(trainers);
        }

        public async Task<ActionResult> TrainerDetails(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));

            var trainer = await _trainerService.GetTrainerByIdAsync(id);
            if (trainer is null)
                return RedirectToAction(nameof(Index));

            return View(trainer);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> CreateTrainer(CreateTrainererViewModel CreatedTrainer)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data And Missing Fields");
                return View(viewName: nameof(Create), CreatedTrainer);
            }

            bool Result = await _trainerService.CreateTrainerAsync(CreatedTrainer);
            if (Result)
                TempData["SuccessMessage"] = "Trainer Created Successfully";

            else
                TempData["ErrorMessage"] = "Failed To Create Trainer , Check Email And Phone";


            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<ActionResult> TrainerEdit(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));
            var trainer = await _trainerService.GetTrainerToUpdate(id);
            if (trainer is null)
                return RedirectToAction(nameof(Index));

            return View(trainer);
        }

        [HttpPost]
        public async Task<ActionResult> TrainerEdit(int id, TrainerToUpdateViewModel TrainerToEdit)
        {
            if (!ModelState.IsValid)
                return View(TrainerToEdit);
            var updateModel = new UpdateTrainerViewModel
            {
                Email = TrainerToEdit.Email,
                Phone = TrainerToEdit.Phone,
                BuildingNumber = TrainerToEdit.BuildingNumber,
                Street = TrainerToEdit.Street,
                City = TrainerToEdit.City,
                Specialties = TrainerToEdit.Specialties
            };

            var Result = await _trainerService.UpdateTrainerDetails(updateModel, id);
            if (Result)
                TempData["SuccessMessage"] = "Trainer Updated Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Update Trainer";

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<ActionResult> Delete(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));
            var trainer = await _trainerService.GetTrainerByIdAsync(id);
            if (trainer == null)
                return RedirectToAction(nameof(Index));

            ViewBag.TrainerId = id;
            ViewBag.TrainerName = trainer.Name;
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> DeleteConfirmed([FromForm] int id)
        {
            var Result = await _trainerService.RemoveTrainer(id);
            if (Result)
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Delete Trainer";
            return RedirectToAction(nameof(Index));


        }
    }
}
