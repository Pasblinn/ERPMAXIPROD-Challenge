# Como Usar o Sistema

## 🚀 Execução Rápida

```bash
# Executar sistema completo
./run-system.sh

# OU executar separadamente:
./start-backend.sh    # Terminal 1
./start-frontend.sh   # Terminal 2
```

## 📖 Fluxo de Uso

### 1. Cadastrar Pessoas
- Acesse "Pessoas" na navegação
- Clique em "Nova Pessoa"
- Preencha nome e idade
- Clique em "Salvar Pessoa"

### 2. Registrar Transações
- Acesse "Transações" na navegação
- Clique em "Nova Transação"
- Selecione a pessoa
- Preencha descrição e valor
- Escolha tipo (Receita/Despesa)
- **Atenção**: Menores de 18 anos só podem ter despesas

### 3. Visualizar Relatórios
- Acesse "Relatórios" na navegação
- Veja totais por pessoa
- Confira totais gerais consolidados

## 🔧 Testando a API

Use o arquivo `test-api.http` com extensões como REST Client no VS Code para testar todos os endpoints.

## 🏛️ Estrutura de Dados

### Pessoa
```json
{
  "id": 1,
  "name": "João Silva",
  "age": 30
}
```

### Transação
```json
{
  "id": 1,
  "description": "Salário mensal",
  "amount": 3000.00,
  "type": 1,  // 0=Despesa, 1=Receita
  "personId": 1
}
```

## ⚠️ Regras Importantes

1. **Menores de idade**: Só podem registrar despesas (type: 0)
2. **Deleção de pessoa**: Remove todas suas transações automaticamente
3. **Valores**: Devem ser sempre positivos
4. **IDs**: Gerados automaticamente de forma sequencial