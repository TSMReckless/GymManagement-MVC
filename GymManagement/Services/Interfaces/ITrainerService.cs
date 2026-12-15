using GymManagement.ViewModels.TrainerViewModels;

namespace GymManagement.Services.Interfaces;

public interface ITrainerService
{
    Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);

    // null → the trainer doesn't exist
    Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);

    Task<bool> IsEmailTakenAsync(string email, int excludeId = 0, CancellationToken ct = default);
    Task<bool> IsPhoneTakenAsync(string phone, int excludeId = 0, CancellationToken ct = default);

    Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);

    Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default);

    // null → not found / true → saved
    Task<bool?> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default);

    // null → not found / false → has sessions / true → deleted
    Task<bool?> DeleteTrainerAsync(int id, CancellationToken ct = default);
}
