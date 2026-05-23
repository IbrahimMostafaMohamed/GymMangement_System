using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymMangementBLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();   

        SessionViewModel? GetSessionById(int sessionId);

        Task<bool> CreateSession(CreateSessionViewModel CreatedSession);

       Task<UpdateSessionViewModel?> GetSessionToUpdate(int sessionId);

        Task<bool> UpdateSession(UpdateSessionViewModel UpdatedSession , int sessionId);

        Task<bool> RemoveSession(int sessionId);

        Task<IEnumerable<TrainerSelectViewModel>> GetAllTrainersForDropDown();

        Task<IEnumerable<CategorySelectViewModel>> GetAllCategoriesForDropDown();


    }
}
