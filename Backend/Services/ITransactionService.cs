using ExpenseTracker.API.DTOs;

namespace ExpenseTracker.API.Services;

/// <summary>
/// Interface para serviço de negócio de transações.
/// Contém validações específicas como restrição de receitas para menores de idade.
/// </summary>
public interface ITransactionService
{
    /// <summary>
    /// Lista todas as transações cadastradas
    /// </summary>
    Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync();
    
    /// <summary>
    /// Lista transações de uma pessoa específica
    /// </summary>
    Task<IEnumerable<TransactionDto>> GetTransactionsByPersonAsync(int personId);
    
    /// <summary>
    /// Cria uma nova transação validando regras de negócio
    /// </summary>
    Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto createTransactionDto);
}