using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.PlanViewModels;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PlanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<IEnumerable<PlanViewModel>> GetAllPlans()
        {
            var Plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync();
            if (Plans is null || !Plans.Any()) return [];

            var PlansViewModel = Plans.Select(P => new PlanViewModel
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });
            return PlansViewModel;

        }

        public async Task<PlanViewModel?> GetPlanById(int id)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetById(id);
            if (plan is null) return null;

            return new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                IsActive = plan.IsActive
            };

        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdate(int PlanId)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan is null || plan.IsActive == false || await HasActiveMemberShips(PlanId)) return null;

            return new UpdatePlanViewModel
            {
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                PlanName = plan.Name,
                Price = plan.Price
            };
        }

        public async Task<bool> UpdatePlan(int PlanId, UpdatePlanViewModel UpdatedPlan)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan is null || await HasActiveMemberShips(PlanId)) return false;

            try
            {
                (plan.Description, plan.Price, plan.DurationDays, plan.UpdatedAt)
                = (UpdatedPlan.Description, UpdatedPlan.Price, UpdatedPlan.DurationDays, DateTime.Now);

                await _unitOfWork.GetRepository<Plan>().Update(plan);
                return await _unitOfWork.SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }

        }

        public async Task<bool> ToggleStatus(int PlanId)
        {
            var Repo = _unitOfWork.GetRepository<Plan>();
            var plan = await Repo.GetById(PlanId);
            if (plan is null || await HasActiveMemberShips(PlanId)) return false;

            plan.IsActive = plan.IsActive == true ? false : true;
            plan.UpdatedAt = DateTime.Now;

            try
            {
                await Repo.Update(plan);
                return await _unitOfWork.SaveChangesAsync() > 0; 
            }
            catch
            {
                return false;
            }
        }


        #region Helper Methods
        private async Task<bool> HasActiveMemberShips(int PlanId)
        {
            var ActiveMemberShips = await _unitOfWork.GetRepository<MemberShip>()
                         .GetAllAsync(X => X.PlanId == PlanId && X.Status == "Active");
            return ActiveMemberShips.Any();
        }


        #endregion
    }
}
