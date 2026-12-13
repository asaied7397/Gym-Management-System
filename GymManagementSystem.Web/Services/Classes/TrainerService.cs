using AutoMapper;
using GymManagementSystem.Data.Entities;
using GymManagementSystem.Web.Repositories.Interfaces;
using GymManagementSystem.Web.ViewModels;

namespace GymManagementSystem.Web.Services.Interfaces
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, ISessionRepository sessionRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerByIdAsync(id, ct);
            if (trainer == null)
            {
                return null;
            }

            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel newTrainer, CancellationToken ct = default)
        {
            if (newTrainer.DateOfBirth is null || newTrainer.Gender is null || newTrainer.Specialties is null)
            {
                return false;
            }

            var isOldEnough = newTrainer.DateOfBirth.Value <= DateOnly.FromDateTime(DateTime.Today.AddYears(-18));
            if (!isOldEnough)
            {
                return false;
            }

            var isMailDuplicate = await _trainerRepository.AnyAsync(t => t.Email == newTrainer.Email, ct);
            if (isMailDuplicate)
            {
                return false;
            }

            var isPhoneDuplicate = await _trainerRepository.AnyAsync(t => t.Phone == newTrainer.Phone, ct);
            if (isPhoneDuplicate)
            {
                return false;
            }

            var trainer = _mapper.Map<Trainer>(newTrainer);

            trainer.HireDate = DateTime.Today;

            return await _trainerRepository.CreateTrainerAsync(trainer, ct);
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefaultAsync(t => t.Id == id, false, ct);
            if (trainer == null)
            {
                return null;
            }

            return _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updatedTrainer, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefaultAsync(t => t.Id == id, true, ct);

            if (trainer == null)
            {
                return false;
            }

            var isMailDuplicate = await _trainerRepository.AnyAsync(t => t.Email == updatedTrainer.Email && t.Id != id, ct);
            if (isMailDuplicate)
            {
                return false;
            }

            var isPhoneDuplicate = await _trainerRepository.AnyAsync(t => t.Phone == updatedTrainer.Phone && t.Id != id, ct);
            if (isPhoneDuplicate)
            {
                return false;
            }

            _mapper.Map(updatedTrainer, trainer);

            var result = await _trainerRepository.UpdateTrainerAsync(trainer, ct);

            return result;
        }


        public async Task<DeleteTrainerViewModel?> GetTrainerToDeleteAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefaultAsync(t => t.Id == id, false, ct);
            if (trainer == null)
            {
                return null;
            }

            var trainerViewModel = _mapper.Map<DeleteTrainerViewModel>(trainer);
            trainerViewModel.HasSessions = await _sessionRepository.AnyAsync(s => s.TrainerId == id, ct) > 0;
            return trainerViewModel;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (trainer == null)
            {
                return false;
            }

            var hasSessions = await _sessionRepository.AnyAsync(s => s.TrainerId == id, ct) > 0;
            if (hasSessions)
            {
                return false;
            }

            return await _trainerRepository.DeleteTrainerAsync(trainer, ct);
        }
    }
}
