using BarberiaLosHermanos.Domain;

namespace BarberiaLosHermanos.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly List<Appointment> _appts = new();
    private int _seq = 0;

    public Appointment Add(Appointment appt)
    {
        _appts.Add(appt);
        return appt;
    }

    public bool Remove(int id)
    {
        var a = _appts.FirstOrDefault(x => x.Id == id);
        if (a is null) return false;
        _appts.Remove(a);
        return true;
    }

    public Appointment? GetById(int id) => _appts.FirstOrDefault(x => x.Id == id);
    public IEnumerable<Appointment> GetAll() => _appts.OrderBy(a => a.FechaHora).ToList();

    public IEnumerable<Appointment> GetByDate(DateOnly date) =>
        _appts.Where(a => DateOnly.FromDateTime(a.FechaHora) == date).OrderBy(a => a.FechaHora).ToList();

    public IEnumerable<Appointment> GetByCustomer(Customer customer) =>
        _appts.Where(a => a.Cliente == customer).OrderBy(a => a.FechaHora).ToList();

    public int NextId() => ++_seq;
}
