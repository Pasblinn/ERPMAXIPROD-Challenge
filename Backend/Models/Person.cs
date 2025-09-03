namespace ExpenseTracker.API.Models;

/// <summary>
/// Representa uma pessoa no sistema de controle de gastos.
/// Contém informações básicas necessárias para identificação e validação de idade.
/// </summary>
public class Person
{
    /// <summary>
    /// Identificador único da pessoa (gerado automaticamente de forma sequencial)
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Nome completo da pessoa
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Idade da pessoa em anos (usada para validar se pode ter receitas)
    /// </summary>
    public int Age { get; set; }
}