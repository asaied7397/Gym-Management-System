using AutoMapper;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.Repositories.Interfaces;
using GymManagementSystem.Web.Services.Interfaces;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository, IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionCardViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessionsWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<SessionCardViewModel>>(sessions);
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel newSession, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            if (!newSession.StartDate.HasValue || !newSession.EndDate.HasValue)
            {
                return false;
            }

            var startDate = newSession.StartDate.Value;
            var endDate = newSession.EndDate.Value;

            if (startDate <= now || endDate <= startDate)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(newSession.Description) || newSession.Capacity < 1 || newSession.Capacity > 25)
            {
                return false;
            }

            var trainerExists = await _trainerRepository.AnyAsync(t => t.Id == newSession.TrainerId, ct);
            // Console.WriteLine($"Trainer exists result: {trainerExists}");
            if (!trainerExists)
            {
                return false;
            }

            var hasConflict = await _sessionRepository.AnyAsync(s => s.TrainerId == newSession.TrainerId && s.StartDate < endDate && s.EndDate > startDate, ct);

            if (hasConflict > 0)
            {
                return false;
            }

            var session = _mapper.Map<Session>(newSession);
            session.CreatedAt = now;
            var result = await _sessionRepository.AddAsync(session, ct);
            return result > 0;
        }

        public async Task<SessionCardViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionWithTrainerAsync(id, ct);

            if (session is null)
            {
                return null;
            }

            return _mapper.Map<SessionCardViewModel>(session);
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetFirstOrDefaultAsync(s => s.Id == id, false, ct);
            if (session is null)
            {
                return null;
            }

            if (session.StartDate <= DateTime.Now)
            {
                return null;
            }

            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updatedSession, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var session = await _sessionRepository.GetFirstOrDefaultAsync(s => s.Id == id, true, ct);

            if (session is null)
            {
                return false;
            }

            if (session.StartDate <= now)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(updatedSession.Description))
            {
                return false;
            }

            if (!updatedSession.StartDate.HasValue || !updatedSession.EndDate.HasValue)
            {
                return false;
            }

            var startDate = updatedSession.StartDate.Value;
            var endDate = updatedSession.EndDate.Value;

            if (startDate <= now || endDate <= startDate)
            {
                return false;
            }

            var trainerExists = await _trainerRepository.AnyAsync(t => t.Id == updatedSession.TrainerId, ct);

            if (!trainerExists)
            {
                return false;
            }

            var hasConflict = await _sessionRepository.AnyAsync(s => s.Id != id && s.TrainerId == updatedSession.TrainerId && s.StartDate < endDate && s.EndDate > startDate, ct);

            if (hasConflict > 0)
            {
                return false;
            }

            _mapper.Map(updatedSession, session);
            session.UpdatedAt = DateTime.Now;
            return await _sessionRepository.UpdateAsync(session, ct) > 0;
        }

        public async Task<SessionCardViewModel?> GetSessionToDeleteAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionWithTrainerAsync(id, ct);
            if (session is null)
            {
                return null;
            }
            if (session.StartDate <= DateTime.Now)
            {
                return null;
            }
            return _mapper.Map<SessionCardViewModel>(session);
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetFirstOrDefaultAsync(s => s.Id == id, true, ct);
            if (session is null)
            {
                return false;
            }
            if (session.StartDate <= DateTime.Now)
            {
                return false;
            }
            var result = await _sessionRepository.DeleteAsync(session, ct);
            return result > 0;
        }

    }
}