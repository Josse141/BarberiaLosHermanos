namespace BarberiaLosHermanos.Services;

public static class ValidationService
{
    public static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || email.StartsWith("@") || email.EndsWith("@"))
            throw new ArgumentException("Correo inválido.");
    }

    public static void ValidatePhone(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.Length < 8)
            throw new ArgumentException("Teléfono inválido (mínimo 8 dígitos).");
    }

    public static DateTime ValidateAppointmentDate(DateTime fechaHora)
    {
        var now = DateTime.Now;
        if (fechaHora < now)
            throw new ArgumentException("No se permite agendar en fechas/horas pasadas.");
        var max = now.Date.AddDays(7).AddDays(1).AddTicks(-1);
        if (fechaHora > max)
            throw new ArgumentException("Solo se puede agendar con máximo una semana de antelación.");
        return fechaHora;
    }
}
