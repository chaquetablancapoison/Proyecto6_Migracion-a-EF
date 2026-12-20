namespace proyecto5.Services;

using proyecto5.Models;
using proyecto5.Repositories;

public class AutoService(AutoRepository autoRepository)
{
    private readonly AutoRepository _autoRepository = autoRepository;

    public List<Auto> FindAll() => _autoRepository.FindAll();

    public int Delete(int id) => _autoRepository.Delete(id);

    public bool ExistOne() => _autoRepository.ExistOne();

    public int Create(string marca, string description) =>
        _autoRepository.Create(marca, description);

    public int Update(int id, string marca, string description) =>
        _autoRepository.Update(id, marca, description);
}
