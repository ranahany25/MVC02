using MVC02.Entities;
using System.Linq.Expressions;

namespace MVC02.Repositories.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
        Task<Member?>GetMemberWithCurrentOrUpComingMembershipAsync(int id, DateTime now,CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int id, CancellationToken ct = default);

    }
}
