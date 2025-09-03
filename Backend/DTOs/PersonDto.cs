namespace ExpenseTracker.API.DTOs;

/// <summary>
/// DTO para criação de uma nova pessoa.
/// Não inclui o Id pois é gerado automaticamente pelo sistema.
/// </summary>
public class CreatePersonDto
{
    /// <summary>
    /// Nome da pessoa (obrigatório)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Idade da pessoa em anos (obrigatório)
    /// </summary>
    public int Age { get; set; }
}

/// <summary>
/// DTO para retorno de dados de uma pessoa.
/// Inclui todas as informações da pessoa.
/// </summary>
public class PersonDto
{
    /// <summary>
    /// Identificador único da pessoa
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Nome da pessoa
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Idade da pessoa em anos
    /// </summary>
    public int Age { get; set; }
}