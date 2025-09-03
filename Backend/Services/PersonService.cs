using ExpenseTracker.API.DTOs;
using ExpenseTracker.API.Models;
using ExpenseTracker.API.Repositories;

namespace ExpenseTracker.API.Services;

/// <summary>
/// Serviço de negócio para operações com pessoas.
/// Implementa validações e orquestra operações entre repositórios.
/// </summary>
public class PersonService : IPersonService
{
    private readonly IPersonRepository _personRepository;
    private readonly ITransactionRepository _transactionRepository;

    public PersonService(IPersonRepository personRepository, ITransactionRepository transactionRepository)
    {
        _personRepository = personRepository;
        _transactionRepository = transactionRepository;
    }

    /// <summary>
    /// Lista todas as pessoas convertendo para DTO
    /// </summary>
    public async Task<IEnumerable<PersonDto>> GetAllPersonsAsync()
    {
        var persons = await _personRepository.GetAllAsync();
        return persons.Select(MapToDto);
    }

    /// <summary>
    /// Busca pessoa por ID com conversão para DTO
    /// </summary>
    public async Task<PersonDto?> GetPersonByIdAsync(int id)
    {
        var person = await _personRepository.GetByIdAsync(id);
        return person != null ? MapToDto(person) : null;
    }

    /// <summary>
    /// Cria nova pessoa com validações de negócio
    /// </summary>
    public async Task<PersonDto> CreatePersonAsync(CreatePersonDto createPersonDto)
    {
        if (string.IsNullOrWhiteSpace(createPersonDto.Name))
            throw new ArgumentException("Nome é obrigatório");
            
        if (createPersonDto.Age < 0)
            throw new ArgumentException("Idade deve ser um valor positivo");

        var person = new Person
        {
            Name = createPersonDto.Name.Trim(),
            Age = createPersonDto.Age
        };

        var createdPerson = await _personRepository.AddAsync(person);
        return MapToDto(createdPerson);
    }

    /// <summary>
    /// Remove pessoa e todas suas transações associadas (conforme especificação)
    /// </summary>
    public async Task<bool> DeletePersonAsync(int id)
    {
        var person = await _personRepository.GetByIdAsync(id);
        if (person == null)
            return false;

        // Remove todas as transações da pessoa antes de remover a pessoa
        await _transactionRepository.DeleteByPersonIdAsync(id);
        
        return await _personRepository.DeleteAsync(id);
    }

    /// <summary>
    /// Converte entidade Person para DTO
    /// </summary>
    private static PersonDto MapToDto(Person person)
    {
        return new PersonDto
        {
            Id = person.Id,
            Name = person.Name,
            Age = person.Age
        };
    }
}