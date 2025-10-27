namespace BarberiaLosHermanos.Domain;

public abstract class ServiceBase
{
    public int Codigo { get; init; }
    public string Nombre { get; protected set; }
    public decimal Precio { get; protected set; }
    public string Descripcion { get; protected set; }

    protected ServiceBase(int codigo, string nombre, decimal precio, string descripcion)
    {
        Codigo = codigo;
        Nombre = nombre;
        Precio = precio;
        Descripcion = descripcion;
    }

    public virtual string Describir() => Descripcion;
    public void ActualizarPrecio(decimal nuevo) => Precio = nuevo;
    public void ActualizarDescripcion(string nueva) => Descripcion = nueva;
    public override string ToString() => $"[{Codigo}] {Nombre} - ₡{Precio:N2}";
}

public class CorteCaballero : ServiceBase
{
    public CorteCaballero(int codigo, decimal precio)
        : base(codigo, "Corte Caballero", precio, "Corte clásico/modernos para caballero.") { }
}

public class AfeitadoClasico : ServiceBase
{
    public AfeitadoClasico(int codigo, decimal precio)
        : base(codigo, "Afeitado Clásico", precio, "Afeitado con toalla caliente, navaja y aftershave.") { }
}

public class ComboCorteBarba : ServiceBase
{
    public ComboCorteBarba(int codigo, decimal precio)
        : base(codigo, "Combo: Corte + Barba", precio, "Paquete combinado de corte y arreglo de barba.") { }
}

public class FacialExpress : ServiceBase
{
    public FacialExpress(int codigo, decimal precio)
        : base(codigo, "Facial Express", precio, "Limpieza y exfoliación facial breve.") { }
}

public class CustomService : ServiceBase
{
    public CustomService(int codigo, string nombre, decimal precio, string descripcion)
        : base(codigo, nombre, precio, descripcion) { }
}
