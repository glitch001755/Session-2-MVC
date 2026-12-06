using AutoMapper;
using GymManagment.Entites;
using GymManagment.Repositories.Interfaces;
using GymManagment.Services.Interfaces;
using GymManagment.ViewModels.Trainers;

namespace GymManagment.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        private readonly ISessionRepository _sessionRepository;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper, ISessionRepository sessionRepository)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
            _sessionRepository = sessionRepository;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, ct: ct);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int trainerId, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, tracking: true, ct: ct);
            if (trainer is null)
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != trainerId, ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != trainerId, ct))
                return false;

            _mapper.Map(model, trainer);
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null)
                return false;

            bool hasAnySessions = await _sessionRepository.AnyAsync(s => s.TrainerId == id, ct);
            if (hasAnySessions)
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}