using BarberiaLosHermanos.Domain;
using BarberiaLosHermanos.Repositories;
using BarberiaLosHermanos.Services;
using BarberiaLosHermanos.UI;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var customerRepo = new CustomerRepository();
var catalogRepo = new ServiceCatalog();
var apptRepo = new AppointmentRepository();

var customerService = new CustomerService(customerRepo);
var catalogService = new CatalogService(catalogRepo);
var apptService = new AppointmentService(apptRepo);

bool adminLogged = false;
bool EnsureAdmin()
{
    if (adminLogged) return true;
    Console.WriteLine("=== Acceso Administrativo ===");
    Console.Write("Usuario: ");
    var u = Console.ReadLine();
    Console.Write("Contraseña: ");
    var p = Console.ReadLine();
    if (AuthService.ValidateCredentials(u ?? string.Empty, p ?? string.Empty))
    {
        adminLogged = true;
        Console.WriteLine("Acceso concedido.");
        return true;
    }
    Console.WriteLine("Credenciales inválidas.");
    return false;
}

Customer SeleccionarClientePorNombre(string nombreIngresado)
{
    var exact = customerService.BuscarPorNombre(nombreIngresado);
    if (exact is not null) return exact;

    var candidatos = customerService.BuscarPorNombreParcial(nombreIngresado).ToList();
    if (candidatos.Count == 0)
    {
        Console.WriteLine("No hay coincidencias.");
        return null;
    }
    if (candidatos.Count == 1) return candidatos[0];

    Console.WriteLine("Se encontraron varias coincidencias:");
    for (int i = 0; i < candidatos.Count; i++)
        Console.WriteLine($"{i+1}. {candidatos[i].ResumenContacto()}");

    while (true)
    {
        Console.Write("Seleccione # o 0 para cancelar: ");
        var s = Console.ReadLine();
        if (int.TryParse(s, out var idx))
        {
            if (idx == 0) return null;
            if (idx >= 1 && idx <= candidatos.Count) return candidatos[idx-1];
        }
        Console.WriteLine("Selección inválida.");
    }
}

void Pausa()
{
    Console.WriteLine();
    Console.Write("Presione ENTER para continuar...");
    Console.ReadLine();
    Console.Clear();
}

void MenuPrincipal()
{
    while (true)
    {
        Console.WriteLine("=== Barbería Los Hermanos ===");
        Console.WriteLine("4. Gestión de Citas");
        Console.WriteLine("5. Control de Clientes");
        Console.WriteLine("6. Servicios y Precios");
        Console.WriteLine("7. Salir");
        Console.Write("Seleccione una opción (4-7): ");
        var opcion = Console.ReadLine();

        Console.Clear();
        switch (opcion)
        {
            case "4": MenuCitas(); break;
            case "5": MenuClientes(); break;
            case "6": MenuServicios(); break;
            case "7": return;
            default: Console.WriteLine("Opción no válida."); Pausa(); break;
        }
    }
}

void MenuCitas()
{
    while (true)
    {
        Console.WriteLine("=== Gestión de Citas ===");
        Console.WriteLine("1. Crear Cita");
        Console.WriteLine("2. Consultar Citas (todas)");
        Console.WriteLine("3. Consultar por Día");
        Console.WriteLine("4. Cancelar Cita");
        Console.WriteLine("5. Volver");
        Console.Write("Opción: ");
        var op = Console.ReadLine();
        Console.Clear();

        try
        {
            if (op == "1")
            {
                var nombre = InputHelper.ReadNonEmpty("Nombre del cliente: ");
                var cliente = SeleccionarClientePorNombre(nombre);
                if (cliente is null)
                {
                    Console.WriteLine("Registrar nuevo cliente...");
                    var tel = InputHelper.ReadNonEmpty("Teléfono: ");
                    var correo = InputHelper.ReadNonEmpty("Correo: ");
                    cliente = customerService.Registrar(nombre, tel, correo);
                }

                Console.WriteLine("Servicios disponibles:");
                foreach (var s in catalogService.Listar())
                    Console.WriteLine($"{s} | {s.Describir()}");
                var codigo = InputHelper.ReadInt("Ingrese el código del servicio: ");
                var servicio = catalogService.Obtener(codigo) ?? throw new ArgumentException("Servicio no existe.");

                var fecha = InputHelper.ReadDateTime();
                var cita = apptService.Crear(cliente, servicio, fecha);
                Console.WriteLine($"Cita creada con ID {cita.Id}");
                Pausa();
            }
            else if (op == "2")
            {
                Console.WriteLine("=== Citas Programadas ===");
                foreach (var a in apptService.Listar())
                    Console.WriteLine(a.Resumen());
                Pausa();
            }
            else if (op == "3")
            {
                var diaStr = InputHelper.ReadNonEmpty("Día a filtrar (dd/MM/yyyy): ");
                var dia = DateOnly.ParseExact(diaStr, "dd/MM/yyyy", null);
                Console.WriteLine($"=== Citas para {dia:dd/MM/yyyy} ===");
                var lista = apptService.ListarPorDia(dia);
                foreach (var a in lista)
                    Console.WriteLine(a.Resumen());
                Pausa();
            }
            else if (op == "4")
            {
                var id = InputHelper.ReadInt("ID de la cita a cancelar: ");
                var ok = apptService.Cancelar(id);
                Console.WriteLine(ok ? "Cita cancelada." : "No se encontró la cita.");
                Pausa();
            }
            else if (op == "5") return;
            else { Console.WriteLine("Opción inválida."); Pausa(); }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Pausa();
        }
    }
}

void MenuClientes()
{
    while (true)
    {
        Console.WriteLine("=== Control de Clientes ===");
        Console.WriteLine("1. Registrar Cliente");
        Console.WriteLine("2. Buscar Cliente");
        Console.WriteLine("3. Listar Clientes");
        Console.WriteLine("4. Historial del Cliente");
        Console.WriteLine("5. Volver");
        Console.Write("Opción: ");
        var op = Console.ReadLine();
        Console.Clear();

        try
        {
            if (op == "1")
            {
                var nombre = InputHelper.ReadNonEmpty("Nombre: ");
                var tel = InputHelper.ReadNonEmpty("Teléfono: ");
                var correo = InputHelper.ReadNonEmpty("Correo: ");
                var c = customerService.Registrar(nombre, tel, correo);
                Console.WriteLine($"Cliente registrado: {c.ResumenContacto()}");
                Pausa();
            }
            else if (op == "2")
            {
                var termino = InputHelper.ReadNonEmpty("Nombre: ");
                var coincidencias = customerService.BuscarPorNombreParcial(termino).ToList();
                if (coincidencias.Count == 0) Console.WriteLine("Sin resultados.");
                else
                {
                    Console.WriteLine($"Resultados ({coincidencias.Count}):");
                    foreach (var c in coincidencias) Console.WriteLine(c.ResumenContacto());
                }
                Pausa();
            }
            else if (op == "3")
            {
                Console.WriteLine("=== Clientes ===");
                foreach (var c in customerService.Listar())
                    Console.WriteLine(c.ResumenContacto());
                Pausa();
            }
            else if (op == "4")
            {
                var termino = InputHelper.ReadNonEmpty("Nombre del cliente: ");
                var c = SeleccionarClientePorNombre(termino);
                if (c is null) { Console.WriteLine("No se seleccionó cliente."); Pausa(); continue; }
                Console.WriteLine($"Historial para {c.NombreCompleto}:");
                var citas = apptService.ListarPorCliente(c);
                if (!citas.Any()) Console.WriteLine("Sin citas registradas.");
                else foreach (var a in citas) Console.WriteLine(a.Resumen());
                Pausa();
            }
            else if (op == "5") return;
            else { Console.WriteLine("Opción inválida."); Pausa(); }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Pausa();
        }
    }
}

void MenuServicios()
{
    while (true)
    {
        Console.WriteLine("=== Servicios y Precios ===");
        Console.WriteLine("1. Ver Catálogo");
        Console.WriteLine("2. Agregar Servicio (admin)");
        Console.WriteLine("3. Actualizar Precio/Descripción (admin)");
        Console.WriteLine("4. Eliminar Servicio (admin)");
        Console.WriteLine("5. Volver");
        Console.Write("Opción: ");
        var op = Console.ReadLine();
        Console.Clear();

        try
        {
            if (op == "1")
            {
                foreach (var s in catalogService.Listar())
                {
                    Console.WriteLine($"{s} | {s.Describir()}");
                }
                Pausa();
            }
            else if (op == "2")
            {
                if (!EnsureAdmin()) { Pausa(); continue; }
                Console.WriteLine("¿Qué desea agregar?");
                Console.WriteLine("1. Servicio predefinido (corte | afeitado | combo | facial)");
                Console.WriteLine("2. Servicio personalizado");
                Console.Write("Opción: ");
                var sel = Console.ReadLine();
                if (sel == "1")
                {
                    Console.WriteLine("Tipos: corte | afeitado | combo | facial");
                    var tipo = InputHelper.ReadNonEmpty("Tipo de servicio: ");
                    var precio = InputHelper.ReadDecimal("Precio (₡): ");
                    var svc = catalogService.AgregarServicio(tipo, precio);
                    Console.WriteLine($"Agregado: {svc}");
                }
                else if (sel == "2")
                {
                    var nombre = InputHelper.ReadNonEmpty("Nombre del servicio: ");
                    var descripcion = InputHelper.ReadNonEmpty("Descripción del servicio: ");
                    var precio = InputHelper.ReadDecimal("Precio (₡): ");
                    var svc = catalogService.AgregarServicioPersonalizado(nombre, descripcion, precio);
                    Console.WriteLine($"Agregado: {svc} | {svc.Describir()}");
                }
                else
                {
                    Console.WriteLine("Opción inválida.");
                }
                Pausa();
            }
            else if (op == "3")
            {
                if (!EnsureAdmin()) { Pausa(); continue; }
                var codigo = InputHelper.ReadInt("Código de servicio: ");
                Console.WriteLine("Deje vacío para omitir un campo.");
                var nuevoPrecio = InputHelper.ReadOptionalDecimal("Nuevo precio (₡): ");
                var nuevaDesc = InputHelper.ReadOptionalString("Nueva descripción: ");
                bool ok = false;
                if (nuevoPrecio.HasValue) ok |= catalogService.ActualizarPrecio(codigo, nuevoPrecio.Value);
                if (!string.IsNullOrWhiteSpace(nuevaDesc)) ok |= catalogService.ActualizarDescripcion(codigo, nuevaDesc!);
                Console.WriteLine(ok ? "Actualización aplicada." : "Servicio no encontrado o sin cambios.");
                Pausa();
            }
            else if (op == "4")
            {
                if (!EnsureAdmin()) { Pausa(); continue; }
                var codigo = InputHelper.ReadInt("Código a eliminar: ");
                Console.WriteLine(catalogService.Eliminar(codigo) ? "Eliminado." : "Servicio no encontrado.");
                Pausa();
            }
            else if (op == "5") return;
            else { Console.WriteLine("Opción inválida."); Pausa(); }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Pausa();
        }
    }
}

try
{
    MenuPrincipal();
}
catch (Exception ex)
{
    Console.WriteLine($"Error no controlado: {ex.Message}");
    Console.WriteLine("La aplicación se cerrará.");
}
