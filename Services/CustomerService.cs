using BarberiaLosHermanos.Domain;
using BarberiaLosHermanos.Repositories;

namespace BarberiaLosHermanos.Services;

public class CustomerService
{
    private readonly ICustomerRepository _repo;

    public CustomerService(ICustomerRepository repo) => _repo = repo;

    public Customer Registrar(string nombre, string telefono, string correo)
    {
        ValidationService.ValidatePhone(telefono);
        ValidationService.ValidateEmail(correo);

        var existing = _repo.FindByName(nombre);
        if (existing is not null)
            throw new InvalidOperationException("Ya existe un cliente con ese nombre.");

        var c = new Customer(nombre, telefono, correo);
        _repo.Add(c);
        return c;
    }

    public Customer? BuscarPorNombre(string nombre) => _repo.FindByName(nombre);
    public IEnumerable<Customer> BuscarPorNombreParcial(string termino) => _repo.FindByNamePartial(termino);
    public IEnumerable<Customer> Listar() => _repo.GetAll();
}
