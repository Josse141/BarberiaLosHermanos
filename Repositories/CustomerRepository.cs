using BarberiaLosHermanos.Domain;

namespace BarberiaLosHermanos.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers = new();

    public void Add(Customer customer) => _customers.Add(customer);

    public Customer? FindByName(string nombre) =>
        _customers.FirstOrDefault(c => c.NombreCompleto.Equals(nombre, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Customer> FindByNamePartial(string termino) =>
        _customers.Where(c => c.NombreCompleto.Contains(termino, StringComparison.OrdinalIgnoreCase)).ToList();

    public IEnumerable<Customer> GetAll() => _customers.AsReadOnly();
}
