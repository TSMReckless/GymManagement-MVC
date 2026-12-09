using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models.Enums;

// A trainer must have exactly one specialty (Documentation.docx).
// [Display] gives the readable text used by the dropdown and the cards.
public enum Specialty
{
    [Display(Name = "General fitness")] GeneralFitness = 1,
    [Display(Name = "Strength training")] StrengthTraining = 2,
    [Display(Name = "Yoga")] Yoga = 3,
    [Display(Name = "Nutrition")] Nutrition = 4,
    [Display(Name = "CrossFit")] CrossFit = 5,
    [Display(Name = "Boxing")] Boxing = 6
}
