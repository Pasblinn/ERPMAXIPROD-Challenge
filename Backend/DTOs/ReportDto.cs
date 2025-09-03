namespace ExpenseTracker.API.DTOs;

/// <summary>
/// DTO para relatório financeiro de uma pessoa específica.
/// Contém totais de receitas, despesas e saldo.
/// </summary>
public class PersonReportDto
{
    /// <summary>
    /// Identificador da pessoa
    /// </summary>
    public int PersonId { get; set; }
    
    /// <summary>
    /// Nome da pessoa
    /// </summary>
    public string PersonName { get; set; } = string.Empty;
    
    /// <summary>
    /// Total de receitas da pessoa
    /// </summary>
    public decimal TotalIncome { get; set; }
    
    /// <summary>
    /// Total de despesas da pessoa
    /// </summary>
    public decimal TotalExpenses { get; set; }
    
    /// <summary>
    /// Saldo líquido da pessoa (receitas - despesas)
    /// </summary>
    public decimal Balance { get; set; }
}

/// <summary>
/// DTO para relatório financeiro geral de todas as pessoas.
/// Inclui dados individuais e totais gerais.
/// </summary>
public class GeneralReportDto
{
    /// <summary>
    /// Lista de relatórios individuais por pessoa
    /// </summary>
    public List<PersonReportDto> PersonReports { get; set; } = new();
    
    /// <summary>
    /// Total geral de receitas de todas as pessoas
    /// </summary>
    public decimal GeneralTotalIncome { get; set; }
    
    /// <summary>
    /// Total geral de despesas de todas as pessoas
    /// </summary>
    public decimal GeneralTotalExpenses { get; set; }
    
    /// <summary>
    /// Saldo líquido geral de todas as pessoas
    /// </summary>
    public decimal GeneralBalance { get; set; }
}