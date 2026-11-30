using MVC02.ViewModels;
using MVC02.ViewModels.Plans;

namespace MVC02.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>>GetAllPlanAsync(CancellationToken ct =default);
        Task<UpdateViewModel?>GetPlanToUpdateAsync(int PlanId ,CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id , UpdateViewModel model ,CancellationToken ct = default);
        Task<bool>ToggleActivationAsync(int Planid ,CancellationToken ct = default);
    }
}
