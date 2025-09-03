import { Person, CreatePersonRequest, Transaction, CreateTransactionRequest, GeneralReport } from '../types';

/**
 * Serviço para comunicação com a API do back-end.
 * Centraliza todas as chamadas HTTP e trata erros de forma consistente.
 */

const API_BASE_URL = 'http://localhost:5000/api';

class ApiService {
  
  /**
   * Método genérico para requisições HTTP com tratamento de erro
   */
  private async request<T>(url: string, options?: RequestInit): Promise<T> {
    try {
      const response = await fetch(`${API_BASE_URL}${url}`, {
        headers: {
          'Content-Type': 'application/json',
          ...options?.headers,
        },
        ...options,
      });

      if (!response.ok) {
        const errorText = await response.text();
        throw new Error(errorText || `HTTP ${response.status}: ${response.statusText}`);
      }

      return await response.json();
    } catch (error) {
      console.error('API Error:', error);
      throw error;
    }
  }

  // ===== OPERAÇÕES COM PESSOAS =====
  
  /**
   * Lista todas as pessoas cadastradas
   */
  async getPersons(): Promise<Person[]> {
    return this.request<Person[]>('/persons');
  }

  /**
   * Busca uma pessoa específica por ID
   */
  async getPersonById(id: number): Promise<Person> {
    return this.request<Person>(`/persons/${id}`);
  }

  /**
   * Cria uma nova pessoa
   */
  async createPerson(data: CreatePersonRequest): Promise<Person> {
    return this.request<Person>('/persons', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  /**
   * Remove uma pessoa e todas suas transações
   */
  async deletePerson(id: number): Promise<void> {
    await this.request(`/persons/${id}`, {
      method: 'DELETE',
    });
  }

  // ===== OPERAÇÕES COM TRANSAÇÕES =====
  
  /**
   * Lista todas as transações cadastradas
   */
  async getTransactions(): Promise<Transaction[]> {
    return this.request<Transaction[]>('/transactions');
  }

  /**
   * Lista transações de uma pessoa específica
   */
  async getTransactionsByPerson(personId: number): Promise<Transaction[]> {
    return this.request<Transaction[]>(`/transactions/person/${personId}`);
  }

  /**
   * Cria uma nova transação
   */
  async createTransaction(data: CreateTransactionRequest): Promise<Transaction> {
    return this.request<Transaction>('/transactions', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  // ===== RELATÓRIOS =====
  
  /**
   * Obtém relatório financeiro geral de todas as pessoas
   */
  async getGeneralReport(): Promise<GeneralReport> {
    return this.request<GeneralReport>('/reports/general');
  }
}

export const apiService = new ApiService();