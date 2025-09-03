#!/bin/bash

# Script para iniciar o front-end React
# Instala dependências se necessário e executa na porta 3000

echo "🚀 Iniciando front-end React..."
echo "📍 URL da aplicação: http://localhost:3000"
echo ""

cd Frontend

# Verificar se Node.js está instalado
if ! command -v node &> /dev/null; then
    echo "❌ Node.js não encontrado. Instale Node.js 16+ primeiro."
    echo "   https://nodejs.org/"
    exit 1
fi

# Instalar dependências se node_modules não existir
if [ ! -d "node_modules" ]; then
    echo "📦 Instalando dependências..."
    npm install
fi

# Executar aplicação
npm start