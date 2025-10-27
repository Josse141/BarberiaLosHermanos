namespace BarberiaLosHermanos.Services;

public static class AuthService
{
    private const string AdminUser = "Barbero";
    private const string AdminPass = "123";

    public static bool ValidateCredentials(string user, string pass) =>
        string.Equals(user, AdminUser, StringComparison.Ordinal) &&
        string.Equals(pass, AdminPass, StringComparison.Ordinal);
}
