using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.TrainerViewModels;
using GymMangementDAL.Entities;
using GymMangementDAL.Entities.Enum;
using GymMangementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync()
        {
            var Trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync();
            if (Trainers is null || !Trainers.Any()) return [];

            var trainerViewModel = Trainers.Select(T => new TrainerViewModel()
            {
                Id = T.Id,
                Name = T.Name,
                Email = T.Email,
                Phone = T.Phone,
                Specialization = T.Specialties.ToString()
            });
            return trainerViewModel;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainererViewModel CreatedTrainerer)
        {
            // Check If The Email Exists
            // Check If The Phone Exists

            if (await IsPhoneExists(CreatedTrainerer.Email , CreatedTrainerer.Id) || await IsEmailExists(CreatedTrainerer.Email , CreatedTrainerer.Id))
                return false;

            var trainer = new Trainer
            {
                Name = CreatedTrainerer.Name,
                Email = CreatedTrainerer.Email,
                Phone = CreatedTrainerer.Phone,
                DateOfBirth = CreatedTrainerer.DateOfBirth,
                Gender = CreatedTrainerer.Gender,
                Address = new Address
                {
                    BuildingNumber = CreatedTrainerer.BuildingNumber,
                    Street = CreatedTrainerer.Street,
                    City = CreatedTrainerer.City,
                },
                Specialties = CreatedTrainerer.Specialties

            };

            await _unitOfWork.GetRepository<Trainer>().Add(trainer);
            return await _unitOfWork.SaveChangesAsync() > 0;
        }

        public async Task<TrainerViewModel?> GetTrainerByIdAsync(int id)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetById(id);
            if (trainer == null) return null;

            var trainerViewModel = new TrainerViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialization = trainer.Specialties.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}",

            };
            return trainerViewModel;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdate(int TrainerId)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer == null) return null;

            return new TrainerToUpdateViewModel()
            {
                Id = trainer.Id,
                Name = trainer.Name, // For Display Only
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialties = trainer.Specialties,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City
            };
        }

        public async Task<bool> RemoveTrainer(int TrainerId)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer == null || await HasActiveSessions(TrainerId)) return false;

            await _unitOfWork.GetRepository<Trainer>().Delete(trainer);
            return await _unitOfWork.SaveChangesAsync() > 0;

        }



        public async Task<bool> UpdateTrainerDetails(UpdateTrainerViewModel updatedTrainer, int TrainerId)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer == null || await IsPhoneExists(updatedTrainer.Phone , TrainerId)
                || await IsEmailExists(updatedTrainer.Email , TrainerId))
                return false;

            trainer.Email = updatedTrainer.Email;
            trainer.Phone = updatedTrainer.Phone;
            trainer.Address.BuildingNumber = updatedTrainer.BuildingNumber;
            trainer.Address.Street = updatedTrainer.Street;
            trainer.Address.City = updatedTrainer.City;
            trainer.UpdatedAt = DateTime.Now;

            await _unitOfWork.GetRepository<Trainer>().Update(trainer);
            return await _unitOfWork.SaveChangesAsync() > 0;
                

          
        }


        #region Helper Methods
        private async Task<bool> IsEmailExists(string email, int trainerId)
        {
            return (await _unitOfWork.GetRepository<Trainer>()
                .GetAllAsync(M => M.Email == email && M.Id != trainerId)).Any();
        }
        private async Task<bool> IsPhoneExists(string phone , int trainerId)
        {
            return (await _unitOfWork.GetRepository<Trainer>()
                .GetAllAsync(M => M.Phone == phone && M.Id != trainerId)).Any();
        }

        private async Task<bool> HasActiveSessions(int Id)
        {
            var ActiveSessions = (await _unitOfWork.GetRepository<Session>()
                    .GetAllAsync(S => S.TrainerId == Id && S.StartDate > DateTime.Now)).Any();

            return ActiveSessions;
        }


        #endregion

    }
}
