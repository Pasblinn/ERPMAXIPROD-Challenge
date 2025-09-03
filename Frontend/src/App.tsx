import React, { useState } from 'react';
import PersonsPage from './pages/PersonsPage';
import TransactionsPage from './pages/TransactionsPage';
import ReportsPage from './pages/ReportsPage';

/**
 * Componente principal da aplicação.
 * Gerencia navegação entre as diferentes funcionalidades do sistema.
 */

type Page = 'persons' | 'transactions' | 'reports';

function App() {
  const [currentPage, setCurrentPage] = useState<Page>('persons');

  /**
   * Renderiza a página atual baseada no estado de navegação
   */
  const renderCurrentPage = () => {
    switch (currentPage) {
      case 'persons':
        return <PersonsPage />;
      case 'transactions':
        return <TransactionsPage />;
      case 'reports':
        return <ReportsPage />;
      default:
        return <PersonsPage />;
    }
  };

  return (
    <div>
      {/* Barra de navegação */}
      <nav className="nav">
        <div className="nav-content">
          <h1>Sistema de Controle de Gastos</h1>
          <div style={{ display: 'flex', gap: '10px', marginLeft: 'auto' }}>
            <button 
              className={currentPage === 'persons' ? 'active' : ''}
              onClick={() => setCurrentPage('persons')}
            >
              Pessoas
            </button>
            <button 
              className={currentPage === 'transactions' ? 'active' : ''}
              onClick={() => setCurrentPage('transactions')}
            >
              Transações
            </button>
            <button 
              className={currentPage === 'reports' ? 'active' : ''}
              onClick={() => setCurrentPage('reports')}
            >
              Relatórios
            </button>
          </div>
        </div>
      </nav>

      {/* Conteúdo principal */}
      <div className="container">
        {renderCurrentPage()}
      </div>
    </div>
  );
}

export default App;