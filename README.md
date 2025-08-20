# RDP Manager v2

Sistema completo para gerenciamento de conexões RDP com interface React.js e API C#.

## 🚀 Como Iniciar a Aplicação

### ⚡ Método Mais Simples (Recomendado)
```cmd
# Duplo clique no arquivo:
INICIAR.bat
```

### 🔧 Método Manual
```cmd
# Terminal 1 - Backend:
cd backend
dotnet run

# Terminal 2 - Frontend:
cd frontend  
npm start
```

### 💻 Via PowerShell
```powershell
.\start-simple.bat
```

## 📍 URLs da Aplicação

- **Frontend (React)**: http://localhost:3000
- **Backend (API)**: http://localhost:5204
- **Swagger**: http://localhost:5204/swagger

## 🔧 Funcionalidades

### ✅ Implementadas:
- ✅ CRUD completo de conexões RDP
- ✅ Criptografia AES-256 para senhas
- ✅ Banco SQLite com Entity Framework
- ✅ Teste de conectividade TCP
- ✅ Conexão RDP via mstsc.exe
- ✅ Download de arquivos .rdp
- ✅ Interface responsiva React + TypeScript
- ✅ Protocol handlers para abertura direta

### 🎯 Botões Disponíveis:
- **🖥️ Conectar**: Abre RDP via desktop (recomendado)
- **📥 Download**: Baixa arquivo .rdp para abrir manualmente
- **🔍 Testar**: Verifica conectividade do servidor
- **📁 RDP**: Download manual do arquivo .rdp
- **✏️ Editar**: Modificar dados da conexão
- **🗑️ Excluir**: Remover conexão

## 🗂️ Estrutura do Projeto

```
rdpmanager-v2/
├── backend/              # API C# (.NET 9)
│   ├── Controllers/      # Endpoints da API
│   ├── Data/            # Contexto do banco (SQLite)
│   ├── Models/          # Modelos de dados
│   ├── Services/        # Serviços (RDP, Criptografia)
│   └── Program.cs       # Configuração da aplicação
├── frontend/            # React.js + TypeScript
│   ├── src/
│   │   ├── components/  # Componentes React
│   │   ├── services/    # Comunicação com API
│   │   ├── types/       # Tipos TypeScript
│   │   └── styles/      # CSS
│   └── public/          # Arquivos estáticos
├── START-APP.bat        # Inicializador automático
├── start-app.ps1        # Script PowerShell completo
├── start-backend.ps1    # Apenas backend
└── start-frontend.ps1   # Apenas frontend
```

## 🔐 Segurança

- **Senhas criptografadas** com AES-256
- **Chave de criptografia** configurável via appsettings.json
- **Validação de entrada** em todos os endpoints
- **CORS configurado** para localhost

## 🐛 Solução de Problemas

### Backend não inicia:
```powershell
# Verificar processos em conflito:
Get-Process | Where-Object {$_.ProcessName -eq "RdpManagerAPI"} | Stop-Process -Force

# Verificar porta ocupada:
netstat -ano | findstr :5204
```

### Frontend não carrega:
```powershell
# Reinstalar dependências:
cd frontend
rm -rf node_modules package-lock.json
npm install
npm start
```

### Erro de conexão RDP:
- Verificar se o servidor está acessível
- Usar o botão "🔍 Testar" primeiro
- Verificar credenciais (usuário/senha)
- Tentar diferentes métodos (Desktop vs Download)

## 📝 Desenvolvimento

### Tecnologias:
- **Backend**: .NET 9, ASP.NET Core, Entity Framework Core, SQLite
- **Frontend**: React 18, TypeScript, Axios, CSS3
- **Banco**: SQLite com migrações automáticas
- **Criptografia**: AES-256-CBC para senhas

### Comandos úteis:
```powershell
# Compilar backend:
dotnet build

# Executar migrações:
dotnet ef database update

# Instalar dependências frontend:
npm install

# Build produção frontend:
npm run build
```

---
*Desenvolvido para gerenciamento eficiente de conexões RDP*

Gerenciador de conexões RDP desenvolvido com React.js + TypeScript no frontend e API C# no backend.

## Estrutura do Projeto

```
rdpmanager-v2/
├── frontend/          # React.js + TypeScript
├── backend/           # API C# (.NET)
└── README.md
```

## Pré-requisitos

- Node.js (versão 16 ou superior)
- .NET 8 SDK
- Git

## Como executar

### Backend (API C#)

1. Navegue para o diretório do backend:
   ```bash
   cd backend
   ```

2. Execute a API:
   ```bash
   dotnet run
   ```

echo API: http://localhost:5204

### Frontend (React.js)

1. Navegue para o diretório do frontend:
   ```bash
   cd frontend
   ```

2. Instale as dependências (apenas na primeira vez):
   ```bash
   npm install
   ```

3. Execute o frontend:
   ```bash
   npm start
   ```

O frontend estará disponível em `http://localhost:3000`

## Funcionalidades

- ✅ Listar conexões RDP
- ✅ Criar nova conexão RDP
- ✅ Editar conexão existente
- ✅ Excluir conexão
- ✅ **Armazenar senhas criptografadas**
- ✅ **Conectar ao servidor RDP REAL** 🚀
- ✅ **Testar conectividade** do servidor
- ✅ **Baixar arquivo .rdp** configurado
- ✅ Interface responsiva
- ✅ **Banco de dados SQLite**

## Tecnologias Utilizadas

### Frontend
- React.js 18
- TypeScript
- Axios (para requisições HTTP)
- CSS3 com design responsivo

### Backend
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQLite Database
- **Integração com mstsc.exe (cliente RDP nativo)**
- **Geração automática de arquivos .rdp**
- **Teste de conectividade TCP**
- Criptografia AES para senhas
- CORS configurado para desenvolvimento

## Endpoints da API

- `GET /api/rdpconnections` - Listar todas as conexões
- `GET /api/rdpconnections/{id}` - Buscar conexão específica
- `POST /api/rdpconnections` - Criar nova conexão
- `PUT /api/rdpconnections/{id}` - Atualizar conexão
- `DELETE /api/rdpconnections/{id}` - Excluir conexão
- `POST /api/rdpconnections/{id}/connect` - **Conectar ao RDP REAL** 🚀
- `POST /api/rdpconnections/{id}/test` - Testar conectividade do servidor
- `GET /api/rdpconnections/{id}/rdp-file` - Baixar arquivo .rdp configurado
- `GET /api/rdpconnections/{id}/password` - Buscar senha descriptografada

## Banco de Dados

O projeto utiliza **SQLite** como banco de dados, que é:
- 🗂️ **Arquivo único** - `rdpmanager.db` 
- 🚀 **Leve e rápido** - ideal para aplicações pequenas e médias
- 🔧 **Sem configuração** - não requer instalação de servidor
- 🔒 **Senhas criptografadas** - usando AES-256

## Próximos Passos

- [ ] ~~Implementar banco de dados (Entity Framework)~~ ✅ **Concluído**
- [ ] ~~Adicionar criptografia para senhas~~ ✅ **Concluído**
- [ ] ~~Implementar conexão RDP real~~ ✅ **Concluído** 🚀
- [ ] Adicionar autenticação/autorização
- [ ] Testes unitários
- [ ] Deploy em produção

## 🚀 **CONEXÃO RDP REAL IMPLEMENTADA!**

### ✨ **Novos Recursos:**
- **🖥️ Conectar** - Abre o cliente RDP nativo do Windows
- **🔍 Testar** - Verifica conectividade TCP antes de conectar  
- **📁 Baixar RDP** - Gera e baixa arquivo .rdp configurado
- **🔐 Senhas Seguras** - Descriptografadas apenas na conexão
- **⚡ Validação** - Testa se servidor está acessível

### 🛠️ **Como Funciona:**
1. **Clique em "Conectar"** → Testa conectividade → Abre RDP nativo
2. **Clique em "Testar"** → Verifica se servidor responde na porta
3. **Clique em "Baixar RDP"** → Gera arquivo .rdp para uso manual
