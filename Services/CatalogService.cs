using BarberiaLosHermanos.Domain;
using BarberiaLosHermanos.Repositories;

namespace BarberiaLosHermanos.Services;

public class CatalogService
{
    private readonly IServiceCatalog _catalog;

    public CatalogService(IServiceCatalog catalog) => _catalog = catalog;

    public IEnumerable<ServiceBase> Listar() => _catalog.GetAll();
    public ServiceBase? Obtener(int codigo) => _catalog.GetByCode(codigo);

    public ServiceBase AgregarServicio(string tipo, decimal precio)
    {
        var code = _catalog.NextCode();
        ServiceBase svc = tipo.ToLower() switch
        {
            "corte" => new CorteCaballero(code, precio),
            "afeitado" => new AfeitadoClasico(code, precio),
            "combo" => new ComboCorteBarba(code, precio),
            "facial" => new FacialExpress(code, precio),
            _ => throw new ArgumentException("Tipo no reconocido. Use: corte | afeitado | combo | facial")
        };
        _catalog.Add(svc);
        return svc;
    }

    public ServiceBase AgregarServicioPersonalizado(string nombre, string descripcion, decimal precio)
    {
        var code = _catalog.NextCode();
        var svc = new CustomService(code, nombre, precio, descripcion);
        _catalog.Add(svc);
        return svc;
    }

    public bool ActualizarPrecio(int codigo, decimal precio) => _catalog.UpdatePrice(codigo, precio);
    public bool ActualizarDescripcion(int codigo, string descripcion) => _catalog.UpdateDescription(codigo, descripcion);
    public bool Eliminar(int codigo) => _catalog.Remove(codigo);
}
