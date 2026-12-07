using MVC02.Entities;
using System.Linq.Expressions;

namespace MVC02.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
        Task<List<Membership>> GeAlltMembershipWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? Predicate=null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId,DateTime now,CancellationToken ct = default);
    }
}
