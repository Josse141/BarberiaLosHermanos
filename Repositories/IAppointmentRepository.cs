using BarberiaLosHermanos.Domain;

namespace BarberiaLosHermanos.Repositories;

public interface IAppointmentRepository
{
    Appointment Add(Appointment appt);
    bool Remove(int id);
    Appointment? GetById(int id);
    IEnumerable<Appointment> GetAll();
    IEnumerable<Appointment> GetByDate(DateOnly date);
    IEnumerable<Appointment> GetByCustomer(Customer customer);
    int NextId();
}
