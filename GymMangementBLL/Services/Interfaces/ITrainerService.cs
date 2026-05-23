using GymMangementBLL.ViewModels.MemberViewModels;
using GymMangementBLL.ViewModels.TrainerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync();

        Task<bool> CreateTrainerAsync(CreateTrainererViewModel CreatedTrainerer);

        Task<TrainerViewModel?> GetTrainerByIdAsync(int id);
        
        Task<TrainerToUpdateViewModel?> GetTrainerToUpdate(int TrainerId);

        Task<bool> RemoveTrainer(int TrainerId);

        Task<bool> UpdateTrainerDetails(UpdateTrainerViewModel updatedTrainer,int TrainerId);


    }   
}
