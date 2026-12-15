using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.TrainerViewModels;

namespace GymManagement.Services;

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _trainerRepository;
    private readonly IMapper _mapper;

    public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
    {
        _trainerRepository = trainerRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
    {
        // Rules are in MappingProfiles/TrainerProfile.cs
        var trainers = await _trainerRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
    }

    public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
    {
        var trainer = await _trainerRepository.GetByIdAsync(id, ct);
        return trainer is null ? null : _mapper.Map<TrainerViewModel>(trainer);
    }

    public Task<bool> IsEmailTakenAsync(string email, int excludeId = 0, CancellationToken ct = default)
        => _trainerRepository.IsEmailTakenAsync(email, excludeId, ct);

    public Task<bool> IsPhoneTakenAsync(string phone, int excludeId = 0, CancellationToken ct = default)
        => _trainerRepository.IsPhoneTakenAsync(phone, excludeId, ct);

    public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
    {
        // CreatedAt (HireDate) is left empty → the database sets GETDATE()
        _trainerRepository.Add(_mapper.Map<Trainer>(model));
        return await _trainerRepository.SaveChangesAsync(ct) > 0;
    }

    public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
    {
        var trainer = await _trainerRepository.GetByIdAsync(id, ct);
        return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
    }

    public async Task<bool?> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
    {
        // Copy the form ONTO the real row, so Id, name, birth date and hire date stay
        var trainer = await _trainerRepository.GetByIdAsync(id, ct);
        if (trainer is null)
        {
            return null;
        }

        _mapper.Map(model, trainer);
        trainer.UpdatedAt = DateTime.Now;

        // trainer is tracked (GetByIdAsync uses FindAsync), so no Update() call:
        // SaveChanges writes only the columns that actually changed
        return await _trainerRepository.SaveChangesAsync(ct) > 0;
    }

    public async Task<bool?> DeleteTrainerAsync(int id, CancellationToken ct = default)
    {
        var trainer = await _trainerRepository.GetByIdAsync(id, ct);
        if (trainer is null)
        {
            return null;
        }

        if (await _trainerRepository.HasSessionsAsync(id, ct))
        {
            return false;
        }

        _trainerRepository.Delete(trainer);
        return await _trainerRepository.SaveChangesAsync(ct) > 0;
    }
}
