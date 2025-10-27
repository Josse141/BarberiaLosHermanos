namespace BarberiaLosHermanos.Domain;

public abstract class Person
{
    public Guid Id { get; } = Guid.NewGuid();
    public string NombreCompleto { get; protected set; }
    public string Telefono { get; protected set; }
    public string Correo { get; protected set; }

    protected Person(string nombreCompleto, string telefono, string correo)
    {
        NombreCompleto = nombreCompleto;
        Telefono = telefono;
        Correo = correo;
    }

    public virtual string ResumenContacto() => $"{NombreCompleto} | Tel: {Telefono} | Email: {Correo}";
}
