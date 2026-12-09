namespace GymManagement.ViewModels.TrainerViewModels;

// Used by Index (cards), Details and the Delete confirmation page
public class TrainerViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public string DateOfBirth { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Specialty { get; set; } = null!;
    public DateTime HireDate { get; set; }
}
