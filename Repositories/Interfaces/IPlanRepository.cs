using MVC02.Entities;
using System.Linq.Expressions;

namespace MVC02.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? Predicate = null, CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync( int id ,CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
