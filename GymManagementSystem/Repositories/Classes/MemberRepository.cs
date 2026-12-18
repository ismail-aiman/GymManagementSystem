using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member, int>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.members
                .AsNoTracking()
                .Include(m=>m.Plans.Where(mb=>mb.EndDate> now)
                .OrderBy(mb=>mb.StartDate).Take(1))
                .ThenInclude(mb=>mb.Plan)   
                .FirstOrDefaultAsync(m => m.Id == memberId, ct); 
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _dbContext
                .members
                .AsNoTracking()
                .Where(m=>m.Id==memberId)
                .Select(m => m.Photo)
                .FirstOrDefaultAsync(ct);
        }
    }
}
