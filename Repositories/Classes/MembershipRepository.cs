using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC02.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>,IMembershipRepository
    {
        private readonly GymDbContext _dbContext;
        public MembershipRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Membership>> GeAlltMembershipWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? Predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Memberships.AsNoTracking()
                .Include(m => m.Plan)
                .Include(m => m.Member);
            if (Predicate is not null) query = query.Where(Predicate);
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                .Where(m => m.MemberId == memberId && m.EndDate > now)
                .MaxAsync(m => (DateTime?)m.EndDate, ct);
        }
    }
}
