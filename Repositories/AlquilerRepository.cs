namespace proyecto5.Repositories;

using Microsoft.EntityFrameworkCore;
using proyecto5.Connection;
using proyecto5.Models;

public class AlquilerRepository(Database database)
{
    private readonly Database _database = database;

    public List<Alquiler> FindAll()
    {
        using var db = _database.CreateContext();
        return db.Alquileres.AsNoTracking().OrderBy(a => a.Id).ToList();
    }

    public int Delete(int id)
    {
        using var db = _database.CreateContext();

        var alquiler = db.Alquileres.Find(id);
        if (alquiler is null) return 0;

        db.Alquileres.Remove(alquiler);
        return db.SaveChanges();
    }

    public bool ExistOne()
    {
        using var db = _database.CreateContext();
        return db.Alquileres.Any();
    }

    public int Create(int clienteId, int autoId, string fechaInicio, string? fechaFin, double precio)
    {
        using var db = _database.CreateContext();

        db.Alquileres.Add(new Alquiler
        {
            ClienteId = clienteId,
            AutoId = autoId,
            FechaInicio = fechaInicio,
            FechaFin = fechaFin,
            Precio = precio
        });
        return db.SaveChanges();
    }

    public int Update(int id, int clienteId, int autoId, string fechaInicio, string? fechaFin, double precio)
    {
        using var db = _database.CreateContext();

        var alquiler = db.Alquileres.Find(id);
        if (alquiler is null) return 0;

        alquiler.ClienteId = clienteId;
        alquiler.AutoId = autoId;
        alquiler.FechaInicio = fechaInicio;
        alquiler.FechaFin = fechaFin;
        alquiler.Precio = precio;
        db.SaveChanges();

        return 1;
    }
}
