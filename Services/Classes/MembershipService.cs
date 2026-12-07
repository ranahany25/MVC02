using AutoMapper;
using MVC02.Entities;
using MVC02.Repositories.Classes;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Membership;

namespace MVC02.Services.Classes
{
    public class MembershipService: IMembershipService
    {
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly PlanRepository _planRepository;

        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper, IMemberRepository memberRepository,PlanRepository planRepository)
        {
            _mapper = mapper;
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        async Task<bool> IMembershipService.CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct)) return false;
            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;
            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;
            if (startDate.Date < now.Date)
                return false;

            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            var entity = new Membership
            {
                MemberId = model.MemberId,
                PlanId = plan.Id,
                CreatedAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays),
            };
            return await _membershipRepository.AddAsync(entity, ct) > 0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var memberships = await _membershipRepository.GeAlltMembershipWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        async Task<IEnumerable<MemberSelectListViewModel>> IMembershipService.GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        async Task<IEnumerable<PlanSelectListViewModel>> IMembershipService.GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(plans => plans.IsActive, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _membershipRepository.FirstOrDefaultAsync(m => m.Id == membershipId && m.EndDate > now,tracking: true,ct: ct);
            if (membership is null) return false;

            int affected;
            if (membership.StartDate > now)
            {
                affected = await _membershipRepository.DeleteAsync(membership, ct);
            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
                affected = await _membershipRepository.UpdateAsync(ct);
            }
            return affected > 0;
        }
    }
}
