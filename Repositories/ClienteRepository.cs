namespace proyecto5.Repositories;

using Microsoft.EntityFrameworkCore;
using proyecto5.Connection;
using proyecto5.Models;

public class ClienteRepository(Database database)
{
    private readonly Database _database = database;

    public List<Cliente> FindAll()
    {
        using var db = _database.CreateContext();
        return db.Clientes.AsNoTracking().OrderBy(c => c.Id).ToList();
    }

    public int Delete(int id)
    {
        using var db = _database.CreateContext();

        var cliente = db.Clientes.Find(id);
        if (cliente is null) return 0;

        db.Clientes.Remove(cliente);
        return db.SaveChanges();
    }

    public bool ExistOne()
    {
        using var db = _database.CreateContext();
        return db.Clientes.Any();
    }

    public int Create(string nombre, string licencia, string telefono)
    {
        using var db = _database.CreateContext();

        db.Clientes.Add(new Cliente { Nombre = nombre, Licencia = licencia, Telefono = telefono });
        return db.SaveChanges();
    }

    public int Update(int id, string nombre, string licencia, string telefono)
    {
        using var db = _database.CreateContext();

        var cliente = db.Clientes.Find(id);
        if (cliente is null) return 0;

        cliente.Nombre = nombre;
        cliente.Licencia = licencia;
        cliente.Telefono = telefono;
        db.SaveChanges();

        return 1;
    }
}
