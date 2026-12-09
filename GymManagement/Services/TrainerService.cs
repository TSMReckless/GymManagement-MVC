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

    public IEnumerable<TrainerViewModel> GetAllTrainers()
    {
        // Rules are in MappingProfiles/TrainerProfile.cs
        return _mapper.Map<IEnumerable<TrainerViewModel>>(_trainerRepository.GetAll());
    }

    public TrainerViewModel? GetTrainerDetails(int id)
    {
        var trainer = _trainerRepository.GetById(id);
        return trainer is null ? null : _mapper.Map<TrainerViewModel>(trainer);
    }

    public bool IsEmailTaken(string email, int excludeId = 0) => _trainerRepository.IsEmailTaken(email, excludeId);

    public bool IsPhoneTaken(string phone, int excludeId = 0) => _trainerRepository.IsPhoneTaken(phone, excludeId);

    public bool CreateTrainer(CreateTrainerViewModel model)
    {
        // CreatedAt (HireDate) is left empty → the database sets GETDATE()
        _trainerRepository.Add(_mapper.Map<Trainer>(model));
        return _trainerRepository.SaveChanges() > 0;
    }

    public TrainerToUpdateViewModel? GetTrainerToUpdate(int id)
    {
        var trainer = _trainerRepository.GetById(id);
        return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
    }

    public bool? UpdateTrainer(int id, TrainerToUpdateViewModel model)
    {
        // Copy the form ONTO the real row, so Id, name, birth date and hire date stay
        var trainer = _trainerRepository.GetById(id);
        if (trainer is null)
        {
            return null;
        }

        _mapper.Map(model, trainer);
        trainer.UpdatedAt = DateTime.Now;

        _trainerRepository.Update(trainer);
        return _trainerRepository.SaveChanges() > 0;
    }

    public bool? DeleteTrainer(int id)
    {
        var trainer = _trainerRepository.GetById(id);
        if (trainer is null)
        {
            return null;
        }

        if (_trainerRepository.HasSessions(id))
        {
            return false;
        }

        _trainerRepository.Delete(trainer);
        return _trainerRepository.SaveChanges() > 0;
    }
}
