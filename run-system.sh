#!/bin/bash

# Script master para executar todo o sistema
# Inicia back-end e front-end simultaneamente em terminais separados

echo "🎯 Sistema de Controle de Gastos Residenciais"
echo "============================================"
echo ""
echo "Este script irá iniciar:"
echo "📊 Back-end .NET API (http://localhost:5000)"
echo "🌐 Front-end React (http://localhost:3000)"
echo ""

# Verificar dependências
echo "🔍 Verificando dependências..."

if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK não encontrado. Instale o .NET 8 SDK primeiro."
    echo "   https://dotnet.microsoft.com/download"
    exit 1
fi

if ! command -v node &> /dev/null; then
    echo "❌ Node.js não encontrado. Instale Node.js 16+ primeiro."
    echo "   https://nodejs.org/"
    exit 1
fi

echo "✅ Dependências encontradas!"
echo ""

# Iniciar back-end em background
echo "🚀 Iniciando back-end..."
cd Backend
dotnet run &
BACKEND_PID=$!

# Aguardar back-end inicializar
sleep 5

# Iniciar front-end
echo "🚀 Iniciando front-end..."
cd ../Frontend

# Instalar dependências se necessário
if [ ! -d "node_modules" ]; then
    echo "📦 Instalando dependências do React..."
    npm install
fi

npm start &
FRONTEND_PID=$!

echo ""
echo "🎉 Sistema iniciado com sucesso!"
echo ""
echo "📱 Acesse a aplicação em: http://localhost:3000"
echo "📋 API disponível em: http://localhost:5000"
echo "📚 Swagger em: http://localhost:5000/swagger"
echo ""
echo "💡 Para parar o sistema, pressione Ctrl+C"

# Aguardar interrupção
trap "echo ''; echo '🛑 Parando sistema...'; kill $BACKEND_PID $FRONTEND_PID 2>/dev/null; exit 0" INT

wait