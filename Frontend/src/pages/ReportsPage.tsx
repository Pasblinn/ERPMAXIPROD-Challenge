import React, { useState, useEffect } from 'react';
import { apiService } from '../services/api';
import { GeneralReport } from '../types';

/**
 * Página de relatórios financeiros.
 * Exibe totais por pessoa e consolidado geral conforme especificação.
 */

const ReportsPage: React.FC = () => {
  const [report, setReport] = useState<GeneralReport | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string>('');

  /**
   * Carrega relatório financeiro da API
   */
  const loadReport = async () => {
    try {
      setLoading(true);
      setError('');
      const data = await apiService.getGeneralReport();
      setReport(data);
    } catch (err) {
      setError(`Erro ao carregar relatório: ${err}`);
    } finally {
      setLoading(false);
    }
  };

  /**
   * Formata valor monetário para exibição
   */
  const formatCurrency = (amount: number): string => {
    return new Intl.NumberFormat('pt-BR', {
      style: 'currency',
      currency: 'BRL'
    }).format(amount);
  };

  /**
   * Determina cor do saldo baseado no valor (positivo = verde, negativo = vermelho)
   */
  const getBalanceColor = (balance: number): string => {
    if (balance > 0) return '#28a745';
    if (balance < 0) return '#dc3545';
    return '#6c757d';
  };

  // Carrega relatório na inicialização
  useEffect(() => {
    loadReport();
  }, []);

  return (
    <div>
      <div className="card">
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px' }}>
          <h2>Relatórios Financeiros</h2>
          <button onClick={loadReport} disabled={loading}>
            {loading ? 'Atualizando...' : 'Atualizar Relatório'}
          </button>
        </div>

        {/* Mensagens de status */}
        {error && <div className="error">{error}</div>}

        {loading && <p>Carregando relatório...</p>}

        {!loading && report && (
          <>
            {/* Relatório por pessoa */}
            <div style={{ marginBottom: '30px' }}>
              <h3>Resumo por Pessoa</h3>
              
              {report.personReports.length === 0 ? (
                <p>Nenhuma pessoa cadastrada no sistema.</p>
              ) : (
                <table>
                  <thead>
                    <tr>
                      <th>ID</th>
                      <th>Nome</th>
                      <th>Total Receitas</th>
                      <th>Total Despesas</th>
                      <th>Saldo</th>
                    </tr>
                  </thead>
                  <tbody>
                    {report.personReports.map((personReport) => (
                      <tr key={personReport.personId}>
                        <td>{personReport.personId}</td>
                        <td>{personReport.personName}</td>
                        <td style={{ color: '#28a745', fontWeight: 'bold' }}>
                          {formatCurrency(personReport.totalIncome)}
                        </td>
                        <td style={{ color: '#dc3545', fontWeight: 'bold' }}>
                          {formatCurrency(personReport.totalExpenses)}
                        </td>
                        <td style={{ 
                          color: getBalanceColor(personReport.balance), 
                          fontWeight: 'bold' 
                        }}>
                          {formatCurrency(personReport.balance)}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>

            {/* Totais gerais */}
            <div style={{ 
              backgroundColor: '#f8f9fa', 
              padding: '20px', 
              borderRadius: '4px',
              border: '2px solid #dee2e6'
            }}>
              <h3 style={{ marginBottom: '15px' }}>Totais Gerais</h3>
              
              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '15px' }}>
                <div style={{ textAlign: 'center' }}>
                  <div style={{ fontSize: '14px', color: '#6c757d', marginBottom: '5px' }}>
                    Total de Receitas
                  </div>
                  <div style={{ fontSize: '24px', fontWeight: 'bold', color: '#28a745' }}>
                    {formatCurrency(report.generalTotalIncome)}
                  </div>
                </div>
                
                <div style={{ textAlign: 'center' }}>
                  <div style={{ fontSize: '14px', color: '#6c757d', marginBottom: '5px' }}>
                    Total de Despesas
                  </div>
                  <div style={{ fontSize: '24px', fontWeight: 'bold', color: '#dc3545' }}>
                    {formatCurrency(report.generalTotalExpenses)}
                  </div>
                </div>
                
                <div style={{ textAlign: 'center' }}>
                  <div style={{ fontSize: '14px', color: '#6c757d', marginBottom: '5px' }}>
                    Saldo Líquido Geral
                  </div>
                  <div style={{ 
                    fontSize: '24px', 
                    fontWeight: 'bold', 
                    color: getBalanceColor(report.generalBalance)
                  }}>
                    {formatCurrency(report.generalBalance)}
                  </div>
                </div>
              </div>
            </div>
          </>
        )}
      </div>
    </div>
  );
};

export default ReportsPage;