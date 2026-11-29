# Api Cadastro de Usuários - Projeto Final Caixa Verso - ADA

*API Restfull desenvolvida em Minimal API .Net para gerenciamento de cadastro de usuários, projeto final do Curso Caixa Verso - ADA Backend C#.*

## Tecnologias Utilizadas

* **.NET 10** Minimal APIs;
* **OpenAPI / Swagger UI** Documentação interativa

---

## Pré-requisitos

Antes de começar, certifique-se de ter instalado em sua máquina:
* [.NET SDK 9.0+](https://microsoft.com)
* Um editor de código (VS Code com C# Dev Kit, Visual Studio 2022+ ou JetBrains Rider)

---

## 🚀 Como Executar o Projeto

### 1. Clonar o repositório
```bash
git clone https://github.com/mafeal/Projeto_Final_API_Usuarios.git
cd Projeto_Final_API_Usuarios
```

### 2. Configurar variáveis de ambiente
Renomeie ou copie o arquivo de exemplo para configurar suas chaves locais (ou utilize o `User Secrets` do .NET):

```bash
dotnet user-secrets init
dotnet user-secrets set "ApiKey" "sua-chave-secreta-local"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Data Source=app.db"
```

### 3. Aplicar Migrations (Banco de Dados)
*Nota: Se o projeto já aplica migrations automaticamente na inicialização, você pode pular esta etapa.*
```bash
dotnet ef database update
```

### 4. Executar a aplicação
```bash
dotnet run --project src/SuaApi.csproj
```
A API estará disponível em `https://localhost:5001` (ou na porta indicada no console).

---

## 📖 Documentação da API (OpenAPI / Swagger)

Com a aplicação em execução em ambiente de desenvolvimento (`Development`), acesse a documentação interativa para testar os endpoints:

* **Swagger UI / Scalar:** `https://localhost:5001/swagger` (ou `/scalar/v1`)
* **Documento JSON OpenAPI:** `https://localhost:5001/openapi/v1.json`

### Autenticação nos testes
Para testar rotas protegidas, inclua o header abaixo nas requisições:
```http
X-Api-Key: sua-chave-secreta-local
```

---

## 🛣️ Principais Endpoints

| Método | Rota | Descrição | Auth |
| :--- | :--- | :--- | :---: |
| `GET` | `/health` | Verifica o status de saúde da API | ❌ |
| `GET` | `/api/v1/items` | Lista todos os registros paginados | ✅ |
| `GET` | `/api/v1/items/{id}` | Busca um registro específico por ID | ✅ |
| `POST` | `/api/v1/items` | Cria um novo registro | ✅ |
| `PUT` | `/api/v1/items/{id}` | Atualiza um registro existente | ✅ |
| `DELETE` | `/api/v1/items/{id}` | Remove um registro | ✅ |

---

## 📁 Estrutura do Projeto

```text
├── src/
│   ├── Endpoints/       # Definição das rotas agrupadas (MapGroup)
│   ├── Models/          # Entidades e DTOs (Records)
│   ├── Data/            # DbContext e Migrations (EF Core)
│   ├── Middlewares/     # Tratamento global de erros e Auth
│   ├── appsettings.json # Configurações da aplicação
│   └── Program.cs       # Configuração de serviços e pipeline HTTP
└── tests/               # Testes unitários e de integração
```

---

## 🧪 Executando os Testes

Para rodar a suíte de testes automatizados:
```bash
dotnet test
```