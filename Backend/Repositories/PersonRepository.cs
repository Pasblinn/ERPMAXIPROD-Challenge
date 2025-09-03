using ExpenseTracker.API.Models;

namespace ExpenseTracker.API.Repositories;

/// <summary>
/// Implementação em memória do repositório de pessoas.
/// Armazena dados em uma lista Thread-Safe para simular um banco de dados.
/// </summary>
public class PersonRepository : IPersonRepository
{
    private readonly List<Person> _persons = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    /// <summary>
    /// Obtém todas as pessoas cadastradas
    /// </summary>
    public Task<IEnumerable<Person>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_persons.AsEnumerable());
        }
    }

    /// <summary>
    /// Busca uma pessoa pelo ID
    /// </summary>
    public Task<Person?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            var person = _persons.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(person);
        }
    }

    /// <summary>
    /// Adiciona uma nova pessoa gerando ID sequencial automaticamente
    /// </summary>
    public Task<Person> AddAsync(Person person)
    {
        lock (_lock)
        {
            person.Id = _nextId++;
            _persons.Add(person);
            return Task.FromResult(person);
        }
    }

    /// <summary>
    /// Remove uma pessoa pelo ID
    /// </summary>
    public Task<bool> DeleteAsync(int id)
    {
        lock (_lock)
        {
            var person = _persons.FirstOrDefault(p => p.Id == id);
            if (person != null)
            {
                _persons.Remove(person);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}