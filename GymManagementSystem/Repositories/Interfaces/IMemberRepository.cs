using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member,int>
    {
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
