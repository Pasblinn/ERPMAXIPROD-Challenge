namespace ExpenseTracker.API.Models;

/// <summary>
/// Representa uma transação financeira (receita ou despesa) no sistema.
/// Cada transação está vinculada a uma pessoa específica.
/// </summary>
public class Transaction
{
    /// <summary>
    /// Identificador único da transação (gerado automaticamente de forma sequencial)
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Descrição detalhada da transação (ex: "Compra de supermercado", "Salário mensal")
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Valor monetário da transação (sempre positivo, o tipo define se é entrada ou saída)
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Tipo da transação: Receita (entrada de dinheiro) ou Despesa (saída de dinheiro)
    /// </summary>
    public TransactionType Type { get; set; }
    
    /// <summary>
    /// Identificador da pessoa responsável pela transação
    /// </summary>
    public int PersonId { get; set; }
}

/// <summary>
/// Enumera os tipos possíveis de transação financeira
/// </summary>
public enum TransactionType
{
    /// <summary>
    /// Despesa - saída de dinheiro (único tipo permitido para menores de idade)
    /// </summary>
    Expense = 0,
    
    /// <summary>
    /// Receita - entrada de dinheiro (não permitido para menores de 18 anos)
    /// </summary>
    Income = 1
}