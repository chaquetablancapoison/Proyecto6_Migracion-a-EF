namespace proyecto5.Screens;

using Microsoft.EntityFrameworkCore;
using proyecto5.Models;
using proyecto5.Services;
using Spectre.Console;

public class MainScreen(
    AutoService autoService,
    ClienteService clienteService,
    AlquilerService alquilerService)
{
    private readonly AutoService _autoService = autoService;
    private readonly ClienteService _clienteService = clienteService;
    private readonly AlquilerService _alquilerService = alquilerService;

    // ---------------- MENÚ PRINCIPAL ----------------
    public void ShowScreen()
    {
        while (true)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new FigletText("AutoService")
                {
                    Color = Color.Green,
                    Justification = Justify.Center
                });

            var option = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Indica la opción a seleccionar:")
                    .HighlightStyle(Color.GreenYellow)
                    .AddChoices("1. Vehículos", "2. Clientes", "3. Alquileres", "4. Salir")
                    .WrapAround());

            switch (option)
            {
                case "1. Vehículos": MenuAutos(); break;
                case "2. Clientes": MenuClientes(); break;
                case "3. Alquileres": MenuAlquileres(); break;
                case "4. Salir":
                    AnsiConsole.MarkupLine("[green]Fin de la aplicación.[/]");
                    return;
            }
        }
    }

    // ---------------- AYUDAS ----------------
    private static string Submenu(string titulo)
    {
        AnsiConsole.Clear();
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"[green]{titulo}[/]")
                .HighlightStyle(Color.GreenYellow)
                .AddChoices("Listar", "Registrar", "Actualizar", "Eliminar", "Volver")
                .WrapAround());
    }

    private static void Pausa()
    {
        AnsiConsole.MarkupLine("\n[grey]Presiona una tecla para continuar...[/]");
        Console.ReadKey(true);
    }

    private static string PedirFecha(string texto, string? defecto = null)
    {
        var prompt = new TextPrompt<string>(texto)
            .Validate(f => DateTime.TryParse(f, out _)
                ? ValidationResult.Success()
                : ValidationResult.Error("[red]Fecha inválida[/]"));

        if (defecto is not null) prompt.DefaultValue(defecto);

        return DateTime.Parse(AnsiConsole.Prompt(prompt)).ToString("yyyy-MM-dd");
    }

    private static string? PedirFechaOpcional(string texto, string? defecto = null)
    {
        var prompt = new TextPrompt<string>(texto)
            .AllowEmpty()
            .Validate(f => string.IsNullOrWhiteSpace(f) || DateTime.TryParse(f, out _)
                ? ValidationResult.Success()
                : ValidationResult.Error("[red]Fecha inválida[/]"));

        if (defecto is not null) prompt.DefaultValue(defecto);

        var respuesta = AnsiConsole.Prompt(prompt);
        return string.IsNullOrWhiteSpace(respuesta)
            ? null
            : DateTime.Parse(respuesta).ToString("yyyy-MM-dd");
    }

    private static double PedirPrecio(double? defecto = null)
    {
        var prompt = new TextPrompt<double>("[Gold3]Precio:[/]")
            .Validate(p => p >= 0
                ? ValidationResult.Success()
                : ValidationResult.Error("[red]El precio no puede ser negativo[/]"));

        if (defecto.HasValue) prompt.DefaultValue(defecto.Value);

        return AnsiConsole.Prompt(prompt);
    }

    // ================= VEHÍCULOS =================
    private void MenuAutos()
    {
        while (true)
        {
            switch (Submenu("Vehículos"))
            {
                case "Listar": ListarAutos(); break;
                case "Registrar": RegistrarAuto(); break;
                case "Actualizar": ActualizarAuto(); break;
                case "Eliminar": EliminarAuto(); break;
                default: return;
            }
        }
    }

    private Auto? SeleccionarAuto(string titulo)
    {
        var autos = _autoService.FindAll();

        if (autos.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No hay vehículos registrados.[/]");
            Pausa();
            return null;
        }

        var opciones = new List<Auto> { new() { Id = 0, Marca = "" } };
        opciones.AddRange(autos);

        var elegido = AnsiConsole.Prompt(
            new SelectionPrompt<Auto>()
                .Title(titulo)
                .UseConverter(a => a.Id == 0
                    ? "[yellow]« Cancelar[/]"
                    : Markup.Escape($"{a.Id} - {a.Marca} ({a.Description})"))
                .AddChoices(opciones));

        return elegido.Id == 0 ? null : elegido;
    }

    private void ListarAutos()
    {
        AnsiConsole.Clear();

        if (!_autoService.ExistOne())
        {
            AnsiConsole.MarkupLine("[yellow]No hay vehículos para mostrar.[/]");
            Pausa();
            return;
        }

        var tabla = new Table().Title("Lista de vehículos").Border(TableBorder.Rounded);
        tabla.AddColumn("Id");
        tabla.AddColumn("Marca");
        tabla.AddColumn("Descripción");

        foreach (var a in _autoService.FindAll())
            tabla.AddRow(a.Id.ToString(), Markup.Escape(a.Marca), Markup.Escape(a.Description));

        AnsiConsole.Write(tabla);
        Pausa();
    }

    private void RegistrarAuto()
    {
        AnsiConsole.Clear();

        var marca = AnsiConsole.Ask<string>("[Gold3]Marca:[/]");
        var descripcion = AnsiConsole.Ask<string>("[Gold3]Descripción:[/]");

        if (!AnsiConsole.Confirm("¿Estás seguro?"))
            AnsiConsole.MarkupLine("[yellow]Operación cancelada.[/]");
        else if (_autoService.Create(marca, descripcion) > 0)
            AnsiConsole.MarkupLine("[green]Vehículo agregado.[/]");

        Pausa();
    }

    private void ActualizarAuto()
    {
        AnsiConsole.Clear();

        var auto = SeleccionarAuto("Selecciona el vehículo a actualizar:");
        if (auto is null) return;

        var marca = AnsiConsole.Prompt(
            new TextPrompt<string>("[Gold3]Marca:[/]").DefaultValue(auto.Marca));
        var descripcion = AnsiConsole.Prompt(
            new TextPrompt<string>("[Gold3]Descripción:[/]").AllowEmpty().DefaultValue(auto.Description));

        if (!AnsiConsole.Confirm("¿Estás seguro?"))
            AnsiConsole.MarkupLine("[yellow]Operación cancelada.[/]");
        else if (_autoService.Update(auto.Id, marca, descripcion) > 0)
            AnsiConsole.MarkupLine("[green]Vehículo actualizado.[/]");
        else
            AnsiConsole.MarkupLine("[red]No se encontró el vehículo.[/]");

        Pausa();
    }

    private void EliminarAuto()
    {
        AnsiConsole.Clear();

        var auto = SeleccionarAuto("Selecciona el vehículo a eliminar:");
        if (auto is null) return;

        if (!AnsiConsole.Confirm("¿Estás seguro que deseas eliminarlo?"))
        {
            AnsiConsole.MarkupLine("[yellow]Operación cancelada.[/]");
            Pausa();
            return;
        }

        try
        {
            if (_autoService.Delete(auto.Id) > 0)
                AnsiConsole.MarkupLine("[green]Vehículo eliminado.[/]");
            else
                AnsiConsole.MarkupLine("[red]No se encontró el vehículo.[/]");
        }
        catch (DbUpdateException)
        {
            AnsiConsole.MarkupLine("[red]No se puede eliminar: el vehículo tiene alquileres registrados.[/]");
        }

        Pausa();
    }

    // ================= CLIENTES =================
    private void MenuClientes()
    {
        while (true)
        {
            switch (Submenu("Clientes"))
            {
                case "Listar": ListarClientes(); break;
                case "Registrar": RegistrarCliente(); break;
                case "Actualizar": ActualizarCliente(); break;
                case "Eliminar": EliminarCliente(); break;
                default: return;
            }
        }
    }

    private Cliente? SeleccionarCliente(string titulo)
    {
        var clientes = _clienteService.FindAll();

        if (clientes.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No hay clientes registrados.[/]");
            Pausa();
            return null;
        }

        var opciones = new List<Cliente> { new() { Id = 0, Nombre = "", Licencia = "", Telefono = "" } };
        opciones.AddRange(clientes);

        var elegido = AnsiConsole.Prompt(
            new SelectionPrompt<Cliente>()
                .Title(titulo)
                .UseConverter(c => c.Id == 0
                    ? "[yellow]« Cancelar[/]"
                    : Markup.Escape($"{c.Id} - {c.Nombre} ({c.Licencia})"))
                .AddChoices(opciones));

        return elegido.Id == 0 ? null : elegido;
    }

    private void ListarClientes()
    {
        AnsiConsole.Clear();

        if (!_clienteService.ExistOne())
        {
            AnsiConsole.MarkupLine("[yellow]No hay clientes para mostrar.[/]");
            Pausa();
            return;
        }

        var tabla = new Table().Title("Lista de clientes").Border(TableBorder.Rounded);
        tabla.AddColumn("Id");
        tabla.AddColumn("Nombre");
        tabla.AddColumn("Licencia");
        tabla.AddColumn("Teléfono");

        foreach (var c in _clienteService.FindAll())
            tabla.AddRow(c.Id.ToString(), Markup.Escape(c.Nombre),
                         Markup.Escape(c.Licencia), Markup.Escape(c.Telefono));

        AnsiConsole.Write(tabla);
        Pausa();
    }

    private void RegistrarCliente()
    {
        AnsiConsole.Clear();

        var nombre = AnsiConsole.Ask<string>("[Gold3]Nombre:[/]");
        var licencia = AnsiConsole.Ask<string>("[Gold3]Licencia:[/]");
        var telefono = AnsiConsole.Ask<string>("[Gold3]Teléfono:[/]");

        if (!AnsiConsole.Confirm("¿Estás seguro?"))
        {
            AnsiConsole.MarkupLine("[yellow]Operación cancelada.[/]");
            Pausa();
            return;
        }

        try
        {
            if (_clienteService.Create(nombre, licencia, telefono) > 0)
                AnsiConsole.MarkupLine("[green]Cliente agregado.[/]");
        }
        catch (DbUpdateException)
        {
            AnsiConsole.MarkupLine("[red]Ya existe un cliente con esa licencia.[/]");
        }

        Pausa();
    }

    private void ActualizarCliente()
    {
        AnsiConsole.Clear();

        var cliente = SeleccionarCliente("Selecciona el cliente a actualizar:");
        if (cliente is null) return;

        var nombre = AnsiConsole.Prompt(
            new TextPrompt<string>("[Gold3]Nombre:[/]").DefaultValue(cliente.Nombre));
        var licencia = AnsiConsole.Prompt(
            new TextPrompt<string>("[Gold3]Licencia:[/]").DefaultValue(cliente.Licencia));
        var telefono = AnsiConsole.Prompt(
            new TextPrompt<string>("[Gold3]Teléfono:[/]").DefaultValue(cliente.Telefono));

        if (!AnsiConsole.Confirm("¿Estás seguro?"))
        {
            AnsiConsole.MarkupLine("[yellow]Operación cancelada.[/]");
            Pausa();
            return;
        }

        try
        {
            if (_clienteService.Update(cliente.Id, nombre, licencia, telefono) > 0)
                AnsiConsole.MarkupLine("[green]Cliente actualizado.[/]");
            else
                AnsiConsole.MarkupLine("[red]No se encontró el cliente.[/]");
        }
        catch (DbUpdateException)
        {
            AnsiConsole.MarkupLine("[red]Ya existe un cliente con esa licencia.[/]");
        }

        Pausa();
    }

    private void EliminarCliente()
    {
        AnsiConsole.Clear();

        var cliente = SeleccionarCliente("Selecciona el cliente a eliminar:");
        if (cliente is null) return;

        if (!AnsiConsole.Confirm("¿Estás seguro que deseas eliminarlo?"))
        {
            AnsiConsole.MarkupLine("[yellow]Operación cancelada.[/]");
            Pausa();
            return;
        }

        try
        {
            if (_clienteService.Delete(cliente.Id) > 0)
                AnsiConsole.MarkupLine("[green]Cliente eliminado.[/]");
            else
                AnsiConsole.MarkupLine("[red]No se encontró el cliente.[/]");
        }
        catch (DbUpdateException)
        {
            AnsiConsole.MarkupLine("[red]No se puede eliminar: el cliente tiene alquileres registrados.[/]");
        }

        Pausa();
    }

    // ================= ALQUILERES =================
    private void MenuAlquileres()
    {
        while (true)
        {
            switch (Submenu("Alquileres"))
            {
                case "Listar": ListarAlquileres(); break;
                case "Registrar": RegistrarAlquiler(); break;
                case "Actualizar": ActualizarAlquiler(); break;
                case "Eliminar": EliminarAlquiler(); break;
                default: return;
            }
        }
    }

    private Alquiler? SeleccionarAlquiler(string titulo)
    {
        var alquileres = _alquilerService.FindAll();

        if (alquileres.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No hay alquileres registrados.[/]");
            Pausa();
            return null;
        }

        var opciones = new List<Alquiler> { new() { Id = 0, FechaInicio = "" } };
        opciones.AddRange(alquileres);

        var elegido = AnsiConsole.Prompt(
            new SelectionPrompt<Alquiler>()
                .Title(titulo)
                .UseConverter(a => a.Id == 0
                    ? "[yellow]« Cancelar[/]"
                    : $"{a.Id} - Cliente {a.ClienteId}, Auto {a.AutoId}, {a.FechaInicio}")
                .AddChoices(opciones));

        return elegido.Id == 0 ? null : elegido;
    }

    private void ListarAlquileres()
    {
        AnsiConsole.Clear();

        if (!_alquilerService.ExistOne())
        {
            AnsiConsole.MarkupLine("[yellow]No hay alquileres para mostrar.[/]");
            Pausa();
            return;
        }

        var clientes = _clienteService.FindAll().ToDictionary(c => c.Id);
        var autos = _autoService.FindAll().ToDictionary(a => a.Id);

        var tabla = new Table().Title("Lista de alquileres").Border(TableBorder.Rounded);
        tabla.AddColumn("Id");
        tabla.AddColumn("Cliente");
        tabla.AddColumn("Vehículo");
        tabla.AddColumn("Inicio");
        tabla.AddColumn("Fin");
        tabla.AddColumn("Precio");

        foreach (var a in _alquilerService.FindAll())
        {
            var nombreCliente = clientes.TryGetValue(a.ClienteId, out var c) ? c.Nombre : "?";
            var marcaAuto = autos.TryGetValue(a.AutoId, out var au) ? au.Marca : "?";

            tabla.AddRow(
                a.Id.ToString(),
                Markup.Escape(nombreCliente),
                Markup.Escape(marcaAuto),
                a.FechaInicio,
                a.FechaFin ?? "[yellow]En curso[/]",
                a.Precio.ToString("N2"));
        }

        AnsiConsole.Write(tabla);
        Pausa();
    }

    private void RegistrarAlquiler()
    {
        AnsiConsole.Clear();

        var cliente = SeleccionarCliente("Selecciona el [green]cliente[/]:");
        if (cliente is null) return;

        var auto = SeleccionarAuto("Selecciona el [green]vehículo[/]:");
        if (auto is null) return;

        var inicio = PedirFecha("[Gold3]Fecha de inicio (yyyy-MM-dd):[/]", DateTime.Today.ToString("yyyy-MM-dd"));
        var fin = PedirFechaOpcional("[Gold3]Fecha de fin (yyyy-MM-dd, vacío si sigue en curso):[/]");
        var precio = PedirPrecio();

        if (!AnsiConsole.Confirm("¿Estás seguro?"))
            AnsiConsole.MarkupLine("[yellow]Operación cancelada.[/]");
        else if (_alquilerService.Create(cliente.Id, auto.Id, inicio, fin, precio) > 0)
            AnsiConsole.MarkupLine("[green]Alquiler registrado.[/]");

        Pausa();
    }

    private void ActualizarAlquiler()
    {
        AnsiConsole.Clear();

        var alquiler = SeleccionarAlquiler("Selecciona el alquiler a actualizar:");
        if (alquiler is null) return;

        var cliente = SeleccionarCliente("Selecciona el [green]nuevo cliente[/]:");
        if (cliente is null) return;

        var auto = SeleccionarAuto("Selecciona el [green]nuevo vehículo[/]:");
        if (auto is null) return;

        var inicio = PedirFecha("[Gold3]Fecha de inicio (yyyy-MM-dd):[/]", alquiler.FechaInicio);
        var fin = PedirFechaOpcional("[Gold3]Fecha de fin (yyyy-MM-dd, vacío si sigue en curso):[/]", alquiler.FechaFin);
        var precio = PedirPrecio(alquiler.Precio);

        if (!AnsiConsole.Confirm("¿Estás seguro?"))
            AnsiConsole.MarkupLine("[yellow]Operación cancelada.[/]");
        else if (_alquilerService.Update(alquiler.Id, cliente.Id, auto.Id, inicio, fin, precio) > 0)
            AnsiConsole.MarkupLine("[green]Alquiler actualizado.[/]");
        else
            AnsiConsole.MarkupLine("[red]No se encontró el alquiler.[/]");

        Pausa();
    }

    private void EliminarAlquiler()
    {
        AnsiConsole.Clear();

        var alquiler = SeleccionarAlquiler("Selecciona el alquiler a eliminar:");
        if (alquiler is null) return;

        if (!AnsiConsole.Confirm("¿Estás seguro que deseas eliminarlo?"))
            AnsiConsole.MarkupLine("[yellow]Operación cancelada.[/]");
        else if (_alquilerService.Delete(alquiler.Id) > 0)
            AnsiConsole.MarkupLine("[green]Alquiler eliminado.[/]");
        else
            AnsiConsole.MarkupLine("[red]No se encontró el alquiler.[/]");

        Pausa();
    }
}
