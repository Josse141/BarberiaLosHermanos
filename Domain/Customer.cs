namespace BarberiaLosHermanos.Domain;

public sealed class Customer : Person
{
    public Customer(string nombreCompleto, string telefono, string correo)
        : base(nombreCompleto, telefono, correo) { }
}
