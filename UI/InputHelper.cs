namespace BarberiaLosHermanos.UI;

public static class InputHelper
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (int.TryParse(s, out var v)) return v;
            Console.WriteLine("Valor no válido. Intente nuevamente.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (decimal.TryParse(s, out var v)) return v;
            Console.WriteLine("Monto no válido. Intente nuevamente.");
        }
    }

    public static decimal? ReadOptionalDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (decimal.TryParse(s, out var v)) return v;
            Console.WriteLine("Monto no válido. Intente nuevamente o deje vacío para omitir.");
        }
    }

    public static string? ReadOptionalString(string prompt)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }

    public static DateTime ReadDateTime(string promptDate = "Fecha (dd/MM/yyyy): ", string promptTime = "Hora 24h (HH:mm): ")
    {
        while (true)
        {
            try
            {
                Console.Write(promptDate);
                var d = Console.ReadLine();
                Console.Write(promptTime);
                var t = Console.ReadLine();
                var fecha = DateTime.ParseExact($"{d} {t}", "dd/MM/yyyy HH:mm", null);
                return fecha;
            }
            catch
            {
                Console.WriteLine("Formato inválido. Ej: Fecha 28/10/2025 y Hora 14:30");
            }
        }
    }

    public static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Console.WriteLine("El valor no puede estar vacío.");
        }
    }
}
