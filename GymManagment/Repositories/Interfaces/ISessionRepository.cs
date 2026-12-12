using GymManagment.Entites;
using System.Linq.Expressions;

namespace GymManagment.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>>? GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>> predicate = null!, CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerByIdAsync(int id, bool tracking = false, CancellationToken ct = default);
    }
}