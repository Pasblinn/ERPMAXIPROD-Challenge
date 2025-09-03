using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.API.DTOs;
using ExpenseTracker.API.Services;

namespace ExpenseTracker.API.Controllers;

/// <summary>
/// Controller para gerenciamento de transações.
/// Expõe endpoints REST para criação e consulta de transações.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    /// <summary>
    /// Lista todas as transações cadastradas
    /// </summary>
    /// <returns>Lista de transações</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetTransactions()
    {
        var transactions = await _transactionService.GetAllTransactionsAsync();
        return Ok(transactions);
    }

    /// <summary>
    /// Lista transações de uma pessoa específica
    /// </summary>
    /// <param name="personId">ID da pessoa</param>
    /// <returns>Lista de transações da pessoa</returns>
    [HttpGet("person/{personId}")]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetTransactionsByPerson(int personId)
    {
        var transactions = await _transactionService.GetTransactionsByPersonAsync(personId);
        return Ok(transactions);
    }

    /// <summary>
    /// Cria uma nova transação
    /// </summary>
    /// <param name="createTransactionDto">Dados da transação a ser criada</param>
    /// <returns>Transação criada com ID gerado</returns>
    [HttpPost]
    public async Task<ActionResult<TransactionDto>> CreateTransaction(CreateTransactionDto createTransactionDto)
    {
        try
        {
            var transaction = await _transactionService.CreateTransactionAsync(createTransactionDto);
            return CreatedAtAction(nameof(GetTransactions), new { id = transaction.Id }, transaction);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}