using ExpenseTracker.API.Models;

namespace ExpenseTracker.API.DTOs;

/// <summary>
/// DTO para criação de uma nova transação.
/// Não inclui o Id pois é gerado automaticamente pelo sistema.
/// </summary>
public class CreateTransactionDto
{
    /// <summary>
    /// Descrição da transação
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Valor da transação (deve ser positivo)
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Tipo da transação (0 = Despesa, 1 = Receita)
    /// </summary>
    public TransactionType Type { get; set; }
    
    /// <summary>
    /// Id da pessoa responsável pela transação
    /// </summary>
    public int PersonId { get; set; }
}

/// <summary>
/// DTO para retorno de dados de uma transação.
/// Inclui todas as informações da transação.
/// </summary>
public class TransactionDto
{
    /// <summary>
    /// Identificador único da transação
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Descrição da transação
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Valor da transação
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Tipo da transação
    /// </summary>
    public TransactionType Type { get; set; }
    
    /// <summary>
    /// Id da pessoa responsável pela transação
    /// </summary>
    public int PersonId { get; set; }
}