using ExpenseTracker.API.DTOs;

namespace ExpenseTracker.API.Services;

/// <summary>
/// Interface para serviço de negócio de pessoas.
/// Contém lógica de validação e operações de alto nível.
/// </summary>
public interface IPersonService
{
    /// <summary>
    /// Lista todas as pessoas cadastradas
    /// </summary>
    Task<IEnumerable<PersonDto>> GetAllPersonsAsync();
    
    /// <summary>
    /// Busca uma pessoa específica por ID
    /// </summary>
    Task<PersonDto?> GetPersonByIdAsync(int id);
    
    /// <summary>
    /// Cria uma nova pessoa validando os dados fornecidos
    /// </summary>
    Task<PersonDto> CreatePersonAsync(CreatePersonDto createPersonDto);
    
    /// <summary>
    /// Remove uma pessoa e todas suas transações associadas
    /// </summary>
    Task<bool> DeletePersonAsync(int id);
}