using MVC02.Entities;
using MVC02.ViewModels.Members;

namespace MVC02.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
    }
}
