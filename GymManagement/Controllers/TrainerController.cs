using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GymManagement.Controllers;

[Authorize]
public class TrainerController : Controller
{
    private const string NotFoundMessage = "Trainer not found";

    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _trainerService.GetAllTrainersAsync(ct));

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
        return trainer is null ? BackToIndexWithError(NotFoundMessage) : View(trainer);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
    {
        await AddUniquenessErrorsAsync(model.Email, model.Phone, 0, ct);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!await _trainerService.CreateTrainerAsync(model, ct))
        {
            ModelState.AddModelError("", "The trainer couldn't be saved. Please try again.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Trainer added successfully";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await _trainerService.GetTrainerToUpdateAsync(id, ct);
        return model is null ? BackToIndexWithError(NotFoundMessage) : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, TrainerToUpdateViewModel model, CancellationToken ct)
    {
        await AddUniquenessErrorsAsync(model.Email, model.Phone, id, ct);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (await _trainerService.UpdateTrainerAsync(id, model, ct) is null)
        {
            return BackToIndexWithError(NotFoundMessage);
        }

        TempData["SuccessMessage"] = "Trainer updated successfully";
        return RedirectToAction(nameof(Details), new { id });
    }

    // Confirmation page only, deletes nothing
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
        return trainer is null ? BackToIndexWithError(NotFoundMessage) : View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await _trainerService.DeleteTrainerAsync(id, ct);

        if (result is null)
        {
            return BackToIndexWithError(NotFoundMessage);
        }

        if (result == false)
        {
            return BackToIndexWithError("Can't delete a trainer who has sessions on the schedule.");
        }

        TempData["SuccessMessage"] = "Trainer deleted successfully";
        return RedirectToAction(nameof(Index));
    }

    private async Task AddUniquenessErrorsAsync(string? email, string? phone, int excludeId, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(email) && await _trainerService.IsEmailTakenAsync(email, excludeId, ct))
        {
            ModelState.AddModelError("Email", "This email is already registered");
        }

        if (!string.IsNullOrWhiteSpace(phone) && await _trainerService.IsPhoneTakenAsync(phone, excludeId, ct))
        {
            ModelState.AddModelError("Phone", "This phone number is already registered");
        }
    }

    private IActionResult BackToIndexWithError(string message)
    {
        TempData["ErrorMessage"] = message;
        return RedirectToAction(nameof(Index));
    }
}

