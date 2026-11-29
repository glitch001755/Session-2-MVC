using GymManagment.Entites;
using System.Linq.Expressions;

namespace GymManagment.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}