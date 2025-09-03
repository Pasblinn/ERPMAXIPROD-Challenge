#!/bin/bash

# Script para iniciar o back-end .NET
# Executa a API na porta 5000 com Swagger habilitado

echo "🚀 Iniciando back-end .NET..."
echo "📍 URL da API: http://localhost:5000"
echo "📚 Swagger: http://localhost:5000/swagger"
echo ""

cd Backend

# Verificar se .NET está instalado
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK não encontrado. Instale o .NET 8 SDK primeiro."
    echo "   https://dotnet.microsoft.com/download"
    exit 1
fi

# Executar aplicação
dotnet run