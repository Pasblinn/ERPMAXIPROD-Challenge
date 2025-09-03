using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.API.DTOs;
using ExpenseTracker.API.Services;

namespace ExpenseTracker.API.Controllers;

/// <summary>
/// Controller para gerenciamento de pessoas.
/// Expõe endpoints REST para CRUD de pessoas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PersonsController : ControllerBase
{
    private readonly IPersonService _personService;

    public PersonsController(IPersonService personService)
    {
        _personService = personService;
    }

    /// <summary>
    /// Lista todas as pessoas cadastradas
    /// </summary>
    /// <returns>Lista de pessoas</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PersonDto>>> GetPersons()
    {
        var persons = await _personService.GetAllPersonsAsync();
        return Ok(persons);
    }

    /// <summary>
    /// Obtém uma pessoa específica pelo ID
    /// </summary>
    /// <param name="id">ID da pessoa</param>
    /// <returns>Dados da pessoa ou 404 se não encontrada</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<PersonDto>> GetPerson(int id)
    {
        var person = await _personService.GetPersonByIdAsync(id);
        if (person == null)
            return NotFound($"Pessoa com ID {id} não encontrada");
        
        return Ok(person);
    }

    /// <summary>
    /// Cria uma nova pessoa
    /// </summary>
    /// <param name="createPersonDto">Dados da pessoa a ser criada</param>
    /// <returns>Pessoa criada com ID gerado</returns>
    [HttpPost]
    public async Task<ActionResult<PersonDto>> CreatePerson(CreatePersonDto createPersonDto)
    {
        try
        {
            var person = await _personService.CreatePersonAsync(createPersonDto);
            return CreatedAtAction(nameof(GetPerson), new { id = person.Id }, person);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Remove uma pessoa e todas suas transações
    /// </summary>
    /// <param name="id">ID da pessoa a ser removida</param>
    /// <returns>204 se removida com sucesso, 404 se não encontrada</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePerson(int id)
    {
        var deleted = await _personService.DeletePersonAsync(id);
        if (!deleted)
            return NotFound($"Pessoa com ID {id} não encontrada");
        
        return NoContent();
    }
}