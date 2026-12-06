using GymManagment.Contexts;
using GymManagment.Entites;
using GymManagment.Repositories.Interfaces;

namespace GymManagment.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
        }
    }
}