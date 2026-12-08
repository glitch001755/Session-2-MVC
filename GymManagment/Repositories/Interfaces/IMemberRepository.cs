using GymManagment.Entites;

namespace GymManagment.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}