using ExpenseTracker.API.DTOs;

namespace ExpenseTracker.API.Services;

/// <summary>
/// Interface para serviço de relatórios financeiros.
/// Responsável por calcular totais e gerar relatórios consolidados.
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Gera relatório financeiro completo com dados individuais e totais gerais
    /// </summary>
    /// <returns>Relatório com dados de todas as pessoas e totais consolidados</returns>
    Task<GeneralReportDto> GetGeneralReportAsync();
}