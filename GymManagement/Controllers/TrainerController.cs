using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class TrainerController : Controller
{
    private const string NotFoundMessage = "Trainer not found";

    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    public IActionResult Index() => View(_trainerService.GetAllTrainers());

    public IActionResult Details(int id)
    {
        var trainer = _trainerService.GetTrainerDetails(id);
        return trainer is null ? BackToIndexWithError(NotFoundMessage) : View(trainer);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateTrainerViewModel model)
    {
        AddUniquenessErrors(model.Email, model.Phone);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!_trainerService.CreateTrainer(model))
        {
            ModelState.AddModelError("", "The trainer couldn't be saved. Please try again.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Trainer added successfully";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var model = _trainerService.GetTrainerToUpdate(id);
        return model is null ? BackToIndexWithError(NotFoundMessage) : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, TrainerToUpdateViewModel model)
    {
        AddUniquenessErrors(model.Email, model.Phone, excludeId: id);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (_trainerService.UpdateTrainer(id, model) is null)
        {
            return BackToIndexWithError(NotFoundMessage);
        }

        TempData["SuccessMessage"] = "Trainer updated successfully";
        return RedirectToAction(nameof(Details), new { id });
    }

    // Confirmation page only, deletes nothing
    public IActionResult Delete(int id)
    {
        var trainer = _trainerService.GetTrainerDetails(id);
        return trainer is null ? BackToIndexWithError(NotFoundMessage) : View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var result = _trainerService.DeleteTrainer(id);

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

    private void AddUniquenessErrors(string? email, string? phone, int excludeId = 0)
    {
        if (!string.IsNullOrWhiteSpace(email) && _trainerService.IsEmailTaken(email, excludeId))
        {
            ModelState.AddModelError("Email", "This email is already registered");
        }

        if (!string.IsNullOrWhiteSpace(phone) && _trainerService.IsPhoneTaken(phone, excludeId))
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
