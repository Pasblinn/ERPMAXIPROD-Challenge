using ExpenseTracker.API.DTOs;
using ExpenseTracker.API.Models;
using ExpenseTracker.API.Repositories;

namespace ExpenseTracker.API.Services;

/// <summary>
/// Serviço para geração de relatórios financeiros.
/// Calcula totais de receitas, despesas e saldos por pessoa e consolidado geral.
/// </summary>
public class ReportService : IReportService
{
    private readonly IPersonRepository _personRepository;
    private readonly ITransactionRepository _transactionRepository;

    public ReportService(IPersonRepository personRepository, ITransactionRepository transactionRepository)
    {
        _personRepository = personRepository;
        _transactionRepository = transactionRepository;
    }

    /// <summary>
    /// Gera relatório financeiro completo:
    /// 1. Lista todas as pessoas com seus totais individuais
    /// 2. Calcula e exibe totais gerais de todas as pessoas
    /// </summary>
    public async Task<GeneralReportDto> GetGeneralReportAsync()
    {
        var persons = await _personRepository.GetAllAsync();
        var allTransactions = await _transactionRepository.GetAllAsync();
        
        var personReports = new List<PersonReportDto>();
        decimal generalTotalIncome = 0;
        decimal generalTotalExpenses = 0;

        // Calcular totais para cada pessoa
        foreach (var person in persons)
        {
            var personTransactions = allTransactions.Where(t => t.PersonId == person.Id).ToList();
            
            // Separar receitas e despesas para cálculo individual
            var income = personTransactions
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);
                
            var expenses = personTransactions
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            var balance = income - expenses;

            // Criar relatório individual da pessoa
            var personReport = new PersonReportDto
            {
                PersonId = person.Id,
                PersonName = person.Name,
                TotalIncome = income,
                TotalExpenses = expenses,
                Balance = balance
            };

            personReports.Add(personReport);

            // Acumular totais gerais
            generalTotalIncome += income;
            generalTotalExpenses += expenses;
        }

        // Retornar relatório consolidado
        return new GeneralReportDto
        {
            PersonReports = personReports,
            GeneralTotalIncome = generalTotalIncome,
            GeneralTotalExpenses = generalTotalExpenses,
            GeneralBalance = generalTotalIncome - generalTotalExpenses
        };
    }
}