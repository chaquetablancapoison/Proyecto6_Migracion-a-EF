namespace proyecto5.Services;

using proyecto5.Models;
using proyecto5.Repositories;

public class AlquilerService(AlquilerRepository alquilerRepository)
{
    private readonly AlquilerRepository _alquilerRepository = alquilerRepository;

    public List<Alquiler> FindAll() => _alquilerRepository.FindAll();

    public int Delete(int id) => _alquilerRepository.Delete(id);

    public bool ExistOne() => _alquilerRepository.ExistOne();

    public int Create(int clienteId, int autoId, string fechaInicio, string? fechaFin, double precio) =>
        _alquilerRepository.Create(clienteId, autoId, fechaInicio, fechaFin, precio);

    public int Update(int id, int clienteId, int autoId, string fechaInicio, string? fechaFin, double precio) =>
        _alquilerRepository.Update(id, clienteId, autoId, fechaInicio, fechaFin, precio);
}
