using BarberiaLosHermanos.Domain;
using BarberiaLosHermanos.Repositories;

namespace BarberiaLosHermanos.Services;

public class AppointmentService
{
    private readonly IAppointmentRepository _repo;

    public AppointmentService(IAppointmentRepository repo) => _repo = repo;

    public Appointment Crear(Customer cliente, ServiceBase servicio, DateTime fechaHora)
    {
        var valid = ValidationService.ValidateAppointmentDate(fechaHora);
        var appt = new Appointment(_repo.NextId(), cliente, servicio, valid);
        return _repo.Add(appt);
    }

    public bool Cancelar(int id) => _repo.Remove(id);
    public IEnumerable<Appointment> Listar() => _repo.GetAll();
    public IEnumerable<Appointment> ListarPorDia(DateOnly dia) => _repo.GetByDate(dia);
    public IEnumerable<Appointment> ListarPorCliente(Customer c) => _repo.GetByCustomer(c);
    public Appointment? Obtener(int id) => _repo.GetById(id);
}
