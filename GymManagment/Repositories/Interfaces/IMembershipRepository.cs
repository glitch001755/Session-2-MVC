using GymManagment.Entites;
using System.Linq.Expressions;

namespace GymManagment.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<List<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);

        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default!);
    }
}