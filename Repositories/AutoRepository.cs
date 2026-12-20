namespace proyecto5.Repositories;

using Microsoft.EntityFrameworkCore;
using proyecto5.Connection;
using proyecto5.Models;

public class AutoRepository(Database database)
{
    private readonly Database _database = database;

    public List<Auto> FindAll()
    {
        using var db = _database.CreateContext();
        return db.Autos.AsNoTracking().OrderBy(a => a.Id).ToList();
    }

    public int Delete(int id)
    {
        using var db = _database.CreateContext();

        var auto = db.Autos.Find(id);
        if (auto is null) return 0;

        db.Autos.Remove(auto);
        return db.SaveChanges();
    }

    public bool ExistOne()
    {
        using var db = _database.CreateContext();
        return db.Autos.Any();
    }

    public int Create(string marca, string description)
    {
        using var db = _database.CreateContext();

        db.Autos.Add(new Auto { Marca = marca, Description = description });
        return db.SaveChanges();
    }

    public int Update(int id, string marca, string description)
    {
        using var db = _database.CreateContext();

        var auto = db.Autos.Find(id);
        if (auto is null) return 0;

        auto.Marca = marca;
        auto.Description = description;
        db.SaveChanges();

        return 1;
    }
}
