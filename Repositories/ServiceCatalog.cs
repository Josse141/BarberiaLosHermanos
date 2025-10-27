using BarberiaLosHermanos.Domain;

namespace BarberiaLosHermanos.Repositories;

public class ServiceCatalog : IServiceCatalog
{
    private readonly List<ServiceBase> _services = new();
    private int _seq = 100;

    public ServiceCatalog()
    {
        Add(new CorteCaballero(NextCode(), 5000));
        Add(new AfeitadoClasico(NextCode(), 4000));
        Add(new ComboCorteBarba(NextCode(), 8000));
        Add(new FacialExpress(NextCode(), 7000));
    }

    public IEnumerable<ServiceBase> GetAll() => _services.OrderBy(s => s.Codigo).ToList();
    public ServiceBase? GetByCode(int code) => _services.FirstOrDefault(s => s.Codigo == code);
    public void Add(ServiceBase service) => _services.Add(service);

    public bool Remove(int code)
    {
        var s = GetByCode(code);
        if (s is null) return false;
        _services.Remove(s);
        return true;
    }

    public bool UpdatePrice(int code, decimal nuevoPrecio)
    {
        var s = GetByCode(code);
        if (s is null) return false;
        s.ActualizarPrecio(nuevoPrecio);
        return true;
    }

    public bool UpdateDescription(int code, string nuevaDescripcion)
    {
        var s = GetByCode(code);
        if (s is null) return false;
        s.ActualizarDescripcion(nuevaDescripcion);
        return true;
    }

    public int NextCode() => ++_seq;
}
