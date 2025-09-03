using ExpenseTracker.API.DTOs;
using ExpenseTracker.API.Models;
using ExpenseTracker.API.Repositories;

namespace ExpenseTracker.API.Services;

/// <summary>
/// Serviço de negócio para operações com transações.
/// Implementa validações específicas como restrição de receitas para menores de idade.
/// </summary>
public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IPersonRepository _personRepository;

    public TransactionService(ITransactionRepository transactionRepository, IPersonRepository personRepository)
    {
        _transactionRepository = transactionRepository;
        _personRepository = personRepository;
    }

    /// <summary>
    /// Lista todas as transações convertendo para DTO
    /// </summary>
    public async Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync()
    {
        var transactions = await _transactionRepository.GetAllAsync();
        return transactions.Select(MapToDto);
    }

    /// <summary>
    /// Lista transações de uma pessoa específica
    /// </summary>
    public async Task<IEnumerable<TransactionDto>> GetTransactionsByPersonAsync(int personId)
    {
        var transactions = await _transactionRepository.GetByPersonIdAsync(personId);
        return transactions.Select(MapToDto);
    }

    /// <summary>
    /// Cria nova transação com validações de negócio:
    /// - Pessoa deve existir
    /// - Valor deve ser positivo
    /// - Menores de 18 anos só podem ter despesas
    /// </summary>
    public async Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto createTransactionDto)
    {
        // Validar se pessoa existe
        var person = await _personRepository.GetByIdAsync(createTransactionDto.PersonId);
        if (person == null)
            throw new ArgumentException($"Pessoa com ID {createTransactionDto.PersonId} não encontrada");

        // Validar valor positivo
        if (createTransactionDto.Amount <= 0)
            throw new ArgumentException("Valor deve ser positivo");

        // Validar descrição
        if (string.IsNullOrWhiteSpace(createTransactionDto.Description))
            throw new ArgumentException("Descrição é obrigatória");

        // REGRA DE NEGÓCIO: Menores de 18 anos só podem ter despesas
        if (person.Age < 18 && createTransactionDto.Type == TransactionType.Income)
            throw new ArgumentException("Menores de 18 anos só podem registrar despesas");

        var transaction = new Transaction
        {
            Description = createTransactionDto.Description.Trim(),
            Amount = createTransactionDto.Amount,
            Type = createTransactionDto.Type,
            PersonId = createTransactionDto.PersonId
        };

        var createdTransaction = await _transactionRepository.AddAsync(transaction);
        return MapToDto(createdTransaction);
    }

    /// <summary>
    /// Converte entidade Transaction para DTO
    /// </summary>
    private static TransactionDto MapToDto(Transaction transaction)
    {
        return new TransactionDto
        {
            Id = transaction.Id,
            Description = transaction.Description,
            Amount = transaction.Amount,
            Type = transaction.Type,
            PersonId = transaction.PersonId
        };
    }
}