namespace GymManagement.Helpers;

// Bound from the "MailSettings" section (Options pattern). Property names must match the keys.
// Password is empty in appsettings.json; the real Gmail App Password lives in User Secrets.
public class MailSettings
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string DisplayName { get; set; } = "Route Gym";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);
}
