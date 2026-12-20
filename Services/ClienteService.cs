namespace proyecto5.Services;

using proyecto5.Models;
using proyecto5.Repositories;

public class ClienteService(ClienteRepository clienteRepository)
{
    private readonly ClienteRepository _clienteRepository = clienteRepository;

    public List<Cliente> FindAll() => _clienteRepository.FindAll();

    public int Delete(int id) => _clienteRepository.Delete(id);

    public bool ExistOne() => _clienteRepository.ExistOne();

    public int Create(string nombre, string licencia, string telefono) =>
        _clienteRepository.Create(nombre, licencia, telefono);

    public int Update(int id, string nombre, string licencia, string telefono) =>
        _clienteRepository.Update(id, nombre, licencia, telefono);
}
