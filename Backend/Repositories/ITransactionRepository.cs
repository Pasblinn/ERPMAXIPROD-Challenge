using ExpenseTracker.API.Models;

namespace ExpenseTracker.API.Repositories;

/// <summary>
/// Interface para repositório de transações.
/// Define operações de criação e consulta para entidade Transaction.
/// </summary>
public interface ITransactionRepository
{
    /// <summary>
    /// Obtém todas as transações cadastradas
    /// </summary>
    /// <returns>Lista de todas as transações</returns>
    Task<IEnumerable<Transaction>> GetAllAsync();
    
    /// <summary>
    /// Obtém transações de uma pessoa específica
    /// </summary>
    /// <param name="personId">Identificador da pessoa</param>
    /// <returns>Lista de transações da pessoa</returns>
    Task<IEnumerable<Transaction>> GetByPersonIdAsync(int personId);
    
    /// <summary>
    /// Adiciona uma nova transação ao repositório
    /// </summary>
    /// <param name="transaction">Dados da transação a ser adicionada</param>
    /// <returns>Transação criada com ID gerado</returns>
    Task<Transaction> AddAsync(Transaction transaction);
    
    /// <summary>
    /// Remove todas as transações de uma pessoa específica
    /// </summary>
    /// <param name="personId">Identificador da pessoa</param>
    /// <returns>Número de transações removidas</returns>
    Task<int> DeleteByPersonIdAsync(int personId);
}