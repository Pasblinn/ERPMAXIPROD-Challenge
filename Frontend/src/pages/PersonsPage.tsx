import React, { useState, useEffect } from 'react';
import { apiService } from '../services/api';
import { Person, CreatePersonRequest } from '../types';

/**
 * Página de gerenciamento de pessoas.
 * Permite listar, criar e deletar pessoas do sistema.
 */

const PersonsPage: React.FC = () => {
  const [persons, setPersons] = useState<Person[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string>('');
  const [success, setSuccess] = useState<string>('');
  const [showForm, setShowForm] = useState(false);
  
  // Estados do formulário
  const [formData, setFormData] = useState<CreatePersonRequest>({
    name: '',
    age: 0
  });

  /**
   * Carrega lista de pessoas da API
   */
  const loadPersons = async () => {
    try {
      setLoading(true);
      setError('');
      const data = await apiService.getPersons();
      setPersons(data);
    } catch (err) {
      setError(`Erro ao carregar pessoas: ${err}`);
    } finally {
      setLoading(false);
    }
  };

  /**
   * Submete formulário de criação de pessoa
   */
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!formData.name.trim()) {
      setError('Nome é obrigatório');
      return;
    }
    
    if (formData.age < 0) {
      setError('Idade deve ser um valor positivo');
      return;
    }

    try {
      setLoading(true);
      setError('');
      await apiService.createPerson(formData);
      setSuccess('Pessoa criada com sucesso!');
      setFormData({ name: '', age: 0 });
      setShowForm(false);
      await loadPersons();
    } catch (err) {
      setError(`Erro ao criar pessoa: ${err}`);
    } finally {
      setLoading(false);
    }
  };

  /**
   * Remove uma pessoa com confirmação
   */
  const handleDelete = async (id: number, name: string) => {
    if (!window.confirm(`Tem certeza que deseja excluir ${name}? Todas as transações dessa pessoa também serão removidas.`)) {
      return;
    }

    try {
      setLoading(true);
      setError('');
      await apiService.deletePerson(id);
      setSuccess('Pessoa removida com sucesso!');
      await loadPersons();
    } catch (err) {
      setError(`Erro ao remover pessoa: ${err}`);
    } finally {
      setLoading(false);
    }
  };

  // Carrega pessoas na inicialização
  useEffect(() => {
    loadPersons();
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
          <h2>Gerenciamento de Pessoas</h2>
          <button onClick={() => setShowForm(!showForm)}>
            {showForm ? 'Cancelar' : 'Nova Pessoa'}
          </button>
        </div>

        {/* Formulário de criação */}
        {showForm && (
          <form onSubmit={handleSubmit} style={{ marginBottom: '20px', padding: '20px', backgroundColor: '#f8f9fa', borderRadius: '4px' }}>
            <h3>Cadastrar Nova Pessoa</h3>
            
            <div className="form-group">
              <label htmlFor="name">Nome:</label>
              <input
                id="name"
                type="text"
                value={formData.name}
                onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                placeholder="Digite o nome da pessoa"
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="age">Idade:</label>
              <input
                id="age"
                type="number"
                value={formData.age || ''}
                onChange={(e) => setFormData({ ...formData, age: parseInt(e.target.value) || 0 })}
                placeholder="Digite a idade"
                min="0"
                required
              />
            </div>

            <button type="submit" disabled={loading}>
              {loading ? 'Salvando...' : 'Salvar Pessoa'}
            </button>
          </form>
        )}

        {/* Mensagens de status */}
        {error && <div className="error">{error}</div>}
        {success && <div className="success">{success}</div>}

        {/* Lista de pessoas */}
        {loading && <p>Carregando...</p>}
        
        {!loading && persons.length === 0 && (
          <p>Nenhuma pessoa cadastrada. Clique em "Nova Pessoa" para começar.</p>
        )}

        {!loading && persons.length > 0 && (
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Nome</th>
                <th>Idade</th>
                <th>Ações</th>
              </tr>
            </thead>
            <tbody>
              {persons.map((person) => (
                <tr key={person.id}>
                  <td>{person.id}</td>
                  <td>{person.name}</td>
                  <td>{person.age} anos</td>
                  <td>
                    <button 
                      className="danger"
                      onClick={() => handleDelete(person.id, person.name)}
                      disabled={loading}
                    >
                      Excluir
                    </button>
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

export default PersonsPage;