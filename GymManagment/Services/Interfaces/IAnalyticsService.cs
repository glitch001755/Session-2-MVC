using GymManagment.ViewModels.Analytics;

namespace GymManagment.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct);
    }
}
