import React, { useState, useEffect } from 'react';
import { apiService } from '../services/api';
import { Transaction, CreateTransactionRequest, Person, TransactionType } from '../types';

/**
 * Página de gerenciamento de transações.
 * Permite listar e criar transações com validação de regras de negócio.
 */

const TransactionsPage: React.FC = () => {
  const [transactions, setTransactions] = useState<Transaction[]>([]);
  const [persons, setPersons] = useState<Person[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string>('');
  const [success, setSuccess] = useState<string>('');
  const [showForm, setShowForm] = useState(false);
  
  // Estados do formulário
  const [formData, setFormData] = useState<CreateTransactionRequest>({
    description: '',
    amount: 0,
    type: TransactionType.Expense,
    personId: 0
  });

  /**
   * Carrega dados necessários para a página
   */
  const loadData = async () => {
    try {
      setLoading(true);
      setError('');
      const [transactionsData, personsData] = await Promise.all([
        apiService.getTransactions(),
        apiService.getPersons()
      ]);
      setTransactions(transactionsData);
      setPersons(personsData);
    } catch (err) {
      setError(`Erro ao carregar dados: ${err}`);
    } finally {
      setLoading(false);
    }
  };

  /**
   * Submete formulário de criação de transação
   */
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!formData.description.trim()) {
      setError('Descrição é obrigatória');
      return;
    }
    
    if (formData.amount <= 0) {
      setError('Valor deve ser positivo');
      return;
    }
    
    if (formData.personId === 0) {
      setError('Selecione uma pessoa');
      return;
    }

    try {
      setLoading(true);
      setError('');
      await apiService.createTransaction(formData);
      setSuccess('Transação criada com sucesso!');
      setFormData({ description: '', amount: 0, type: TransactionType.Expense, personId: 0 });
      setShowForm(false);
      await loadData();
    } catch (err) {
      setError(`Erro ao criar transação: ${err}`);
    } finally {
      setLoading(false);
    }
  };

  /**
   * Obtém nome da pessoa pelo ID
   */
  const getPersonName = (personId: number): string => {
    const person = persons.find(p => p.id === personId);
    return person ? person.name : 'Pessoa não encontrada';
  };

  /**
   * Formata tipo de transação para exibição
   */
  const formatTransactionType = (type: TransactionType): string => {
    return type === TransactionType.Income ? 'Receita' : 'Despesa';
  };

  /**
   * Formata valor monetário
   */
  const formatCurrency = (amount: number): string => {
    return new Intl.NumberFormat('pt-BR', {
      style: 'currency',
      currency: 'BRL'
    }).format(amount);
  };

  // Carrega dados na inicialização
  useEffect(() => {
    loadData();
  }, []);

  // Limpa mensagens após 3 segundos
  useEffect(() => {
    if (success) {
      const timer = setTimeout(() => setSuccess(''), 3000);
      return () => clearTimeout(timer);
    }
  }, [success]);

  return (
    <div>
      <div className="card">
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px' }}>
          <h2>Gerenciamento de Transações</h2>
          <button 
            onClick={() => setShowForm(!showForm)}
            disabled={persons.length === 0}
          >
            {showForm ? 'Cancelar' : 'Nova Transação'}
          </button>
        </div>

        {persons.length === 0 && !loading && (
          <div style={{ padding: '20px', backgroundColor: '#fff3cd', borderRadius: '4px', marginBottom: '20px' }}>
            <p>⚠️ É necessário cadastrar ao menos uma pessoa antes de criar transações.</p>
          </div>
        )}

        {/* Formulário de criação */}
        {showForm && (
          <form onSubmit={handleSubmit} style={{ marginBottom: '20px', padding: '20px', backgroundColor: '#f8f9fa', borderRadius: '4px' }}>
            <h3>Cadastrar Nova Transação</h3>
            
            <div className="form-group">
              <label htmlFor="person">Pessoa:</label>
              <select
                id="person"
                value={formData.personId}
                onChange={(e) => setFormData({ ...formData, personId: parseInt(e.target.value) })}
                required
              >
                <option value={0}>Selecione uma pessoa</option>
                {persons.map((person) => (
                  <option key={person.id} value={person.id}>
                    {person.name} ({person.age} anos)
                  </option>
                ))}
              </select>
            </div>

            <div className="form-group">
              <label htmlFor="description">Descrição:</label>
              <input
                id="description"
                type="text"
                value={formData.description}
                onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                placeholder="Ex: Compra de supermercado, Salário mensal"
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="amount">Valor (R$):</label>
              <input
                id="amount"
                type="number"
                step="0.01"
                min="0.01"
                value={formData.amount || ''}
                onChange={(e) => setFormData({ ...formData, amount: parseFloat(e.target.value) || 0 })}
                placeholder="0,00"
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="type">Tipo:</label>
              <select
                id="type"
                value={formData.type}
                onChange={(e) => setFormData({ ...formData, type: parseInt(e.target.value) as TransactionType })}
                required
              >
                <option value={TransactionType.Expense}>Despesa</option>
                <option value={TransactionType.Income}>Receita</option>
              </select>
              {formData.personId > 0 && persons.find(p => p.id === formData.personId)?.age !== undefined && persons.find(p => p.id === formData.personId)!.age < 18 && (
                <small style={{ color: '#dc3545', display: 'block', marginTop: '5px' }}>
                  ⚠️ Menores de 18 anos só podem registrar despesas
                </small>
              )}
            </div>

            <button type="submit" disabled={loading}>
              {loading ? 'Salvando...' : 'Salvar Transação'}
            </button>
          </form>
        )}

        {/* Mensagens de status */}
        {error && <div className="error">{error}</div>}
        {success && <div className="success">{success}</div>}

        {/* Lista de transações */}
        {loading && <p>Carregando...</p>}
        
        {!loading && transactions.length === 0 && (
          <p>Nenhuma transação cadastrada. Clique em "Nova Transação" para começar.</p>
        )}

        {!loading && transactions.length > 0 && (
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Descrição</th>
                <th>Pessoa</th>
                <th>Tipo</th>
                <th>Valor</th>
              </tr>
            </thead>
            <tbody>
              {transactions.map((transaction) => (
                <tr key={transaction.id}>
                  <td>{transaction.id}</td>
                  <td>{transaction.description}</td>
                  <td>{getPersonName(transaction.personId)}</td>
                  <td>
                    <span style={{ 
                      color: transaction.type === TransactionType.Income ? '#28a745' : '#dc3545',
                      fontWeight: 'bold'
                    }}>
                      {formatTransactionType(transaction.type)}
                    </span>
                  </td>
                  <td style={{ 
                    color: transaction.type === TransactionType.Income ? '#28a745' : '#dc3545',
                    fontWeight: 'bold'
                  }}>
                    {formatCurrency(transaction.amount)}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
};

export default TransactionsPage;