using ExpenseTracker.API.Models;

namespace ExpenseTracker.API.Repositories;

/// <summary>
/// Implementação em memória do repositório de transações.
/// Armazena dados em uma lista Thread-Safe para simular um banco de dados.
/// </summary>
public class TransactionRepository : ITransactionRepository
{
    private readonly List<Transaction> _transactions = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    /// <summary>
    /// Obtém todas as transações cadastradas
    /// </summary>
    public Task<IEnumerable<Transaction>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_transactions.AsEnumerable());
        }
    }

    /// <summary>
    /// Filtra transações por pessoa específica
    /// </summary>
    public Task<IEnumerable<Transaction>> GetByPersonIdAsync(int personId)
    {
        lock (_lock)
        {
            var transactions = _transactions.Where(t => t.PersonId == personId);
            return Task.FromResult(transactions);
        }
    }

    /// <summary>
    /// Adiciona nova transação gerando ID sequencial automaticamente
    /// </summary>
    public Task<Transaction> AddAsync(Transaction transaction)
    {
        lock (_lock)
        {
            transaction.Id = _nextId++;
            _transactions.Add(transaction);
            return Task.FromResult(transaction);
        }
    }

    /// <summary>
    /// Remove todas as transações de uma pessoa (usado quando pessoa é deletada)
    /// </summary>
    public Task<int> DeleteByPersonIdAsync(int personId)
    {
        lock (_lock)
        {
            var transactionsToRemove = _transactions.Where(t => t.PersonId == personId).ToList();
            foreach (var transaction in transactionsToRemove)
            {
                _transactions.Remove(transaction);
            }
            return Task.FromResult(transactionsToRemove.Count);
        }
    }
}