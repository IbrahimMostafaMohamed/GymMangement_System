using GymMangementBLL.ViewModels.PlanViewModels;
using GymMangementDAL.Entities;


namespace GymMangementBLL.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlans();

        Task<PlanViewModel?> GetPlanById(int id);

        Task<UpdatePlanViewModel?> GetPlanToUpdate(int PlanId);

        Task<bool> UpdatePlan(int PlanId, UpdatePlanViewModel UpdatedPlan);

        Task<bool> ToggleStatus(int PlanId);

    }
}
