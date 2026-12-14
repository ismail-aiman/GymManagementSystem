using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership,int>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership,bool>>? predicate = null, CancellationToken ct = default);
    }
}
