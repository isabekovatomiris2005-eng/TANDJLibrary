using System.Text.RegularExpressions;

namespace TANDJLibrary.Identity.Application.Validators;

public static partial class RegistrationValidator
{
    public static (bool IsValid, string? Error) ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !EmailRegex().IsMatch(email))
            return (false, "Invalid email format.");
        return (true, null);
    }

    public static (bool IsValid, string? Error) ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            return (false, "Password must be at least 8 characters.");
        if (!password.Any(char.IsUpper))
            return (false, "Password must contain at least one uppercase letter.");
        if (!password.Any(char.IsDigit))
            return (false, "Password must contain at least one number.");
        return (true, null);
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
