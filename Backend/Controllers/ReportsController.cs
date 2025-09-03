using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.API.DTOs;
using ExpenseTracker.API.Services;

namespace ExpenseTracker.API.Controllers;

/// <summary>
/// Controller para geração de relatórios financeiros.
/// Expõe endpoint para consulta de totais conforme especificação.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>
    /// Gera relatório financeiro completo:
    /// - Lista todas as pessoas com totais individuais (receitas, despesas, saldo)
    /// - Exibe totais gerais consolidados de todas as pessoas
    /// </summary>
    /// <returns>Relatório financeiro completo</returns>
    [HttpGet("general")]
    public async Task<ActionResult<GeneralReportDto>> GetGeneralReport()
    {
        var report = await _reportService.GetGeneralReportAsync();
        return Ok(report);
    }
}