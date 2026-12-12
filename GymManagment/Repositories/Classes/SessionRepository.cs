using GymManagment.Contexts;
using GymManagment.Entites;
using GymManagment.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagment.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>>? GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>> predicate = null!, CancellationToken ct = default)
        {
            IQueryable<Session> query = _dbContext.Sessions
                                         .AsNoTracking()
                                         .Include(s => s.Trainer);

            if (predicate is not null)
                query = query.Where(predicate);

            return await query.OrderByDescending(s => s.StartDate).ToListAsync(ct);
        }

        public async Task<Session?> GetSessionWithTrainerByIdAsync(int id, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Session> query = _dbContext.Sessions.Include(s => s.Trainer);

            if (!tracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(s => s.Id == id, ct);
        }
    }
}