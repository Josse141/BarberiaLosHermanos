using BarberiaLosHermanos.Domain;

namespace BarberiaLosHermanos.Repositories;

public interface IServiceCatalog
{
    IEnumerable<ServiceBase> GetAll();
    ServiceBase? GetByCode(int code);
    void Add(ServiceBase service);
    bool Remove(int code);
    bool UpdatePrice(int code, decimal nuevoPrecio);
    bool UpdateDescription(int code, string nuevaDescripcion);
    int NextCode();
}
