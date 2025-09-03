using ExpenseTracker.API.Models;

namespace ExpenseTracker.API.Repositories;

/// <summary>
/// Interface para repositório de pessoas.
/// Define operações básicas de CRUD para entidade Person.
/// </summary>
public interface IPersonRepository
{
    /// <summary>
    /// Obtém todas as pessoas cadastradas
    /// </summary>
    /// <returns>Lista de todas as pessoas</returns>
    Task<IEnumerable<Person>> GetAllAsync();
    
    /// <summary>
    /// Obtém uma pessoa específica pelo ID
    /// </summary>
    /// <param name="id">Identificador da pessoa</param>
    /// <returns>Pessoa encontrada ou null se não existir</returns>
    Task<Person?> GetByIdAsync(int id);
    
    /// <summary>
    /// Adiciona uma nova pessoa ao repositório
    /// </summary>
    /// <param name="person">Dados da pessoa a ser adicionada</param>
    /// <returns>Pessoa criada com ID gerado</returns>
    Task<Person> AddAsync(Person person);
    
    /// <summary>
    /// Remove uma pessoa do repositório
    /// </summary>
    /// <param name="id">Identificador da pessoa a ser removida</param>
    /// <returns>True se removida com sucesso, false se não encontrada</returns>
    Task<bool> DeleteAsync(int id);
}