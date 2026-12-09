using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace GymManagement.Helpers;

public static class EnumExtensions
{
    // "StrengthTraining" → "Strength training" (from [Display(Name = ...)], else the plain name)
    public static string GetDisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
    }
}
