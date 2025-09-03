/**
 * Tipos TypeScript para comunicação com a API.
 * Espelham os DTOs do back-end para garantir consistência.
 */

export interface Person {
  id: number;
  name: string;
  age: number;
}

export interface CreatePersonRequest {
  name: string;
  age: number;
}

export interface Transaction {
  id: number;
  description: string;
  amount: number;
  type: TransactionType;
  personId: number;
}

export interface CreateTransactionRequest {
  description: string;
  amount: number;
  type: TransactionType;
  personId: number;
}

export enum TransactionType {
  Expense = 0,
  Income = 1
}

export interface PersonReport {
  personId: number;
  personName: string;
  totalIncome: number;
  totalExpenses: number;
  balance: number;
}

export interface GeneralReport {
  personReports: PersonReport[];
  generalTotalIncome: number;
  generalTotalExpenses: number;
  generalBalance: number;
}