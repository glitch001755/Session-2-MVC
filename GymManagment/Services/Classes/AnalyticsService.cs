using GymManagment.Entites;
using GymManagment.Repositories.Interfaces;
using GymManagment.Services.Interfaces;
using GymManagment.ViewModels.Analytics;

namespace GymManagment.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Session> _sessionRepository;
        private readonly IPlanRepository _planRepository;

        public AnalyticsService(IGenericRepository<Member> memberRepository, IGenericRepository<Trainer> trainerRepository,
            IGenericRepository<Session> sessionRepository, IPlanRepository planRepository)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _planRepository = planRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct)
        {
            var now = DateTime.Now;
            var allPlans = await _planRepository.GetAllAsync(ct);
            var activePlans = allPlans.Where(p => p.IsActive);

            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: ct),
                ActiveMembers = await _memberRepository.CountAsync(m => m.MemberSubscriptions
                    .Any(s => s.StartDate <= now && s.EndDate > now), ct),
                TotalTrainers = await _trainerRepository.CountAsync(ct: ct),
                ActivePlans = activePlans.Count(),
                UpcomingSessions = await _sessionRepository.CountAsync(s => s.StartDate > now, ct),
                OngoingSessions = await _sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now, ct),
                CompletedSessions = await _sessionRepository.CountAsync(s => s.EndDate <= now, ct)
            };

        }
    }
}
