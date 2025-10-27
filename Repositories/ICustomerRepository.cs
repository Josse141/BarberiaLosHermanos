using BarberiaLosHermanos.Domain;

namespace BarberiaLosHermanos.Repositories;

public interface ICustomerRepository
{
    void Add(Customer customer);
    Customer? FindByName(string nombre);
    IEnumerable<Customer> FindByNamePartial(string termino);
    IEnumerable<Customer> GetAll();
}
