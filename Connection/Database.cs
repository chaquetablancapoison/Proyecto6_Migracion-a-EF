namespace proyecto5.Connection;

using Microsoft.EntityFrameworkCore;
using proyecto5.Models;

public class Database(string dbPath)
{
    private readonly DbContextOptions<AppDbContext> _options =
        new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={dbPath}")
            .Options;

    // Cada operación usa su propio contexto (equivale a abrir una conexión por operación)
    public AppDbContext CreateContext() => new(_options);

    // Crea las tablas si no existen y carga los datos de prueba
    public void Initialize()
    {
        using var db = CreateContext();
        db.Database.EnsureCreated();

        if (!db.Clientes.Any())
        {
            db.Clientes.AddRange(
                new Cliente { Nombre = "Juan Pérez",     Licencia = "LIC-001", Telefono = "809-555-0101" },
                new Cliente { Nombre = "María Gómez",    Licencia = "LIC-002", Telefono = "809-555-0102" },
                new Cliente { Nombre = "Carlos Ramírez", Licencia = "LIC-003", Telefono = "809-555-0103" },
                new Cliente { Nombre = "Ana Martínez",   Licencia = "LIC-004", Telefono = "809-555-0104" },
                new Cliente { Nombre = "Luis Fernández", Licencia = "LIC-005", Telefono = "809-555-0105" });
        }

        if (!db.Autos.Any())
        {
            db.Autos.AddRange(
                new Auto { Marca = "Toyota",  Description = "Corolla 2020, sedán blanco" },
                new Auto { Marca = "Honda",   Description = "Civic 2019, sedán gris" },
                new Auto { Marca = "Hyundai", Description = "Tucson 2021, SUV negra" },
                new Auto { Marca = "Kia",     Description = "Rio 2022, hatchback rojo" },
                new Auto { Marca = "Nissan",  Description = "Sentra 2018, sedán azul" });
        }

        db.SaveChanges();

        if (!db.Alquileres.Any())
        {
            var c = db.Clientes.OrderBy(x => x.Id).Take(5).ToList();
            var a = db.Autos.OrderBy(x => x.Id).Take(5).ToList();

            if (c.Count == 5 && a.Count == 5)
            {
                db.Alquileres.AddRange(
                    new Alquiler { ClienteId = c[0].Id, AutoId = a[0].Id, FechaInicio = "2026-10-01", FechaFin = "2026-10-05", Precio = 200 },
                    new Alquiler { ClienteId = c[0].Id, AutoId = a[1].Id, FechaInicio = "2026-10-10", FechaFin = "2026-10-12", Precio = 120 },
                    new Alquiler { ClienteId = c[1].Id, AutoId = a[0].Id, FechaInicio = "2026-10-06", FechaFin = "2026-10-09", Precio = 150 },
                    new Alquiler { ClienteId = c[2].Id, AutoId = a[2].Id, FechaInicio = "2026-10-15", FechaFin = "2026-10-20", Precio = 400 },
                    new Alquiler { ClienteId = c[3].Id, AutoId = a[3].Id, FechaInicio = "2026-11-01", FechaFin = "2026-11-03", Precio = 90 },
                    new Alquiler { ClienteId = c[4].Id, AutoId = a[4].Id, FechaInicio = "2026-11-05", FechaFin = null,          Precio = 180 });

                db.SaveChanges();
            }
        }
    }
}
