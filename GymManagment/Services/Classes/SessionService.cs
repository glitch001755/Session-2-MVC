using AutoMapper;
using GymManagment.Entites;
using GymManagment.Repositories.Interfaces;
using GymManagment.Services.Interfaces;
using GymManagment.ViewModels.Sessions;

namespace GymManagment.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<Trainer> _trainerRepository;

        public SessionService(ISessionRepository sessionRepository, IMapper mapper, IGenericRepository<Trainer> trainerRepository)
        {
            _sessionRepository = sessionRepository;
            _mapper = mapper;
            _trainerRepository = trainerRepository;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(string? search = null, CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessionsWithTrainerAsync(ct: ct)!;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.ToLower();
                sessions = sessions
                    .Where(s => s.Description.ToLower().Contains(term)
                             || s.Trainer.Name.ToLower().Contains(term))
                    .ToList();
            }

            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionWithTrainerByIdAsync(id, ct: ct);
            if (session is null)
                return null;

            return _mapper.Map<SessionDetailsViewModel>(session);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            if (model.StartDate <= now)
                return false;

            if (model.EndDate <= model.StartDate)
                return false;

            if (model.Capacity < 1 || model.Capacity > 25)
                return false;

            var trainer = await _trainerRepository.GetByIdAsync(model.TrainerId, ct);
            if (trainer is null)
                return false;

            var session = _mapper.Map<Session>(model);

            return await _sessionRepository.AddAsync(session, ct) > 0;
        }

        public async Task<IEnumerable<TrainerDropdownViewModel>> GetTrainersDropdownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerDropdownViewModel>>(trainers);
        }

        public async Task<UpdateSessionViewModel?> GetSessionForUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var session = await _sessionRepository.GetByIdAsync(model.Id, ct);
            if (session is null)
                return false;

            if (session.StartDate <= now)
                return false;

            if (model.StartDate <= now || model.EndDate <= model.StartDate)
                return false;

            var trainer = await _trainerRepository.GetByIdAsync(model.TrainerId, ct);
            if (trainer is null)
                return false;

            _mapper.Map(model, session);

            return await _sessionRepository.UpdateAsync(ct) > 0;
        }

        public async Task<DeleteSessionViewModel?> GetSessionForDeleteAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionWithTrainerByIdAsync(id);
            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return _mapper.Map<DeleteSessionViewModel>(session);
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionWithTrainerByIdAsync(id);
            if (session is null)
                return false;

            if (session.StartDate <= DateTime.Now)
                return false;

            _mapper.Map<DeleteSessionViewModel>(session);
            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }
    }
}