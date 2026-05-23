using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.AnalyticsViewModels;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsData()
        {
            var Sessions = await _unitOfWork.SessionRepository.GetAllAsync();
            return new AnalyticsViewModel
            {
                ActiveMembers = (await _unitOfWork.GetRepository<MemberShip>()
                                                  .GetAllAsync(X => X.Status == "Active"))
                                                  .Count(),
                TotalMembers = (await _unitOfWork.GetRepository<Member>()
                                                  .GetAllAsync())
                                                  .Count(),
                TotalTrainers = (await _unitOfWork.GetRepository<Trainer>()
                                                  .GetAllAsync())
                                                  .Count(),
                UpComingSessions = Sessions.Count(X => X.StartDate > DateTime.Now),
                OngoingSessions = Sessions.Count(X => X.StartDate <= DateTime.Now && X.EndDate >= DateTime.Now),
                CompletedSessions = Sessions.Count(X => X.EndDate < DateTime.Now)



            };
        }
    }
}
