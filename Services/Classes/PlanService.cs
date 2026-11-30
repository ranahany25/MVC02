using Microsoft.AspNetCore.Mvc;
using MVC02.Repositories.Classes;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels;
using MVC02.ViewModels.Plans;

namespace MVC02.Services.Classes
{
    public class PlanService:IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository,IMembershipRepository membershipRepository) 
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans= await _planRepository.GetAllAsync(ct:ct);

            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                Price = p.Price,
            });
        }

        public async Task<UpdateViewModel?> GetPlanToUpdateAsync(int PlanId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(PlanId, ct);
            if (plan is null || !plan.IsActive) return null;

            if (await HasCurrentMembershipsAsync(PlanId ,ct )) return null;
            

            return new UpdateViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,

            };
        }

        public async Task<bool> ToggleActivationAsync(int Planid, CancellationToken ct = default)
        {
            var plan =await _planRepository.GetPlanByIdAsync(Planid, ct);
            if(plan is null || (plan.IsActive &&await HasCurrentMembershipsAsync(Planid,ct))) 
                return false;
            plan.IsActive= !plan.IsActive;
            plan.UpdatedAt= DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;

        }

        public async Task<bool> UpdatePlanAsync(int id, UpdateViewModel model, CancellationToken ct = default)
        {
            var plan =await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null|| !plan.IsActive) return false;
            if(await HasCurrentMembershipsAsync(id , ct))return false;
            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt= DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
        }
        #region Helper Methods
        private Task<bool> HasCurrentMembershipsAsync(int PlanId, CancellationToken ct)
        {
            var now = DateTime.Now;
            return _membershipRepository.AnyAsync(m => m.PlanId == PlanId && m.EndDate> now, ct);
        }
        #endregion
    }
}
