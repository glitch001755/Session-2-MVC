using GymManagment.Entites;
using System.Linq.Expressions;

namespace GymManagment.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Member entity, CancellationToken ct = default);
    }
}