namespace GymManagement.Validation;

// Regex rules shared by the member and trainer forms
public static class ValidationPatterns
{
    // Egyptian mobile: 010 / 011 / 012 / 015 + 8 digits
    public const string EgyptianPhone = @"^(010|011|012|015)\d{8}$";
    public const string EgyptianPhoneMessage = "Enter a valid Egyptian mobile number (010, 011, 012 or 015 + 8 digits)";

    // Street / City: letters, numbers and spaces only
    public const string AddressText = @"^[a-zA-Z0-9 ]+$";
    public const string AddressTextMessage = "Use letters, numbers and spaces only";
}
