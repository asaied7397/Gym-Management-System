using GymManagementSystem.Web.Repositories.Interfaces;
using GymManagementSystem.Web.Services.Interfaces;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IPlanRepository _planRepository;
        private readonly ISessionRepository _sessionRepository;

        public AnalyticsService(
            IMemberRepository memberRepository,
            ITrainerRepository trainerRepository,
            IPlanRepository planRepository,
            ISessionRepository sessionRepository)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _planRepository = planRepository;
            _sessionRepository = sessionRepository;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.Now;
            var today = now.Date;
            var tomorrow = today.AddDays(1);

            var analyticsData = new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: cancellationToken),

                ActiveMembers = await _memberRepository.CountAsync(m => m.Memberships.Any(ms => ms.StartDate < tomorrow && ms.EndDate >= today), cancellationToken),

                TotalTrainers = await _trainerRepository.CountAsync(ct: cancellationToken),
                TotalActivePlans = await _planRepository.CountAsync(p => p.IsActive, cancellationToken),
                UpcomingSessions = await _sessionRepository.CountAsync(s => s.StartDate > now, cancellationToken),
                OnGoingSessions = await _sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now, cancellationToken),

                CompletedSessions = await _sessionRepository.CountAsync(s => s.EndDate <= now, cancellationToken)
            };

            return analyticsData;
        }
    }
}