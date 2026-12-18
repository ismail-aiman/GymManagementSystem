using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership,int>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            return  predicate is null?
                await _dbContext.Memberships.AsNoTracking().Include(m => m.Member).Include(m => m.Plan).ToListAsync(ct)
                :await _dbContext.Memberships.AsNoTracking().Include(m => m.Member).Include(m => m.Plan).Where(predicate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.Where(m=>m.MemberId==memberId && m.EndDate>now).MaxAsync(m=>(DateTime?)m.EndDate,ct);
        }
    }
}
