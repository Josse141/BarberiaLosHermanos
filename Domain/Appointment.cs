namespace BarberiaLosHermanos.Domain;

public class Appointment
{
    public int Id { get; init; }
    public Customer Cliente { get; init; }
    public ServiceBase Servicio { get; init; }
    public DateTime FechaHora { get; init; }

    public Appointment(int id, Customer cliente, ServiceBase servicio, DateTime fechaHora)
    {
        Id = id;
        Cliente = cliente;
        Servicio = servicio;
        FechaHora = fechaHora;
    }

    public string Resumen() =>
        $"ID {Id} | {FechaHora:dd/MM/yyyy HH:mm} | {Servicio.Nombre} | {Cliente.NombreCompleto} ({Cliente.Telefono})";
}
