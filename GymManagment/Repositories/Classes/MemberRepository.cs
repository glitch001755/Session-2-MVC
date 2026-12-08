using GymManagment.Contexts;
using GymManagment.Entites;
using GymManagment.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagment.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberSubscriptions
                    .Where(ms => ms.EndDate > now)
                    .OrderBy(ms => ms.StartDate)
                    .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return Set.AsNoTracking().Where(m => m.Id == memberId)
             .Select(m => m.Photo)
             .FirstOrDefaultAsync();
        }
    }
}