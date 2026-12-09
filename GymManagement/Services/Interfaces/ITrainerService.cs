using GymManagement.ViewModels.TrainerViewModels;

namespace GymManagement.Services.Interfaces;

public interface ITrainerService
{
    IEnumerable<TrainerViewModel> GetAllTrainers();

    // null → the trainer doesn't exist
    TrainerViewModel? GetTrainerDetails(int id);

    bool IsEmailTaken(string email, int excludeId = 0);
    bool IsPhoneTaken(string phone, int excludeId = 0);

    bool CreateTrainer(CreateTrainerViewModel model);

    TrainerToUpdateViewModel? GetTrainerToUpdate(int id);

    // null → not found / true → saved
    bool? UpdateTrainer(int id, TrainerToUpdateViewModel model);

    // null → not found / false → has sessions / true → deleted
    bool? DeleteTrainer(int id);
}
