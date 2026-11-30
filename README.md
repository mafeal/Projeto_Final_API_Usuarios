# Api Cadastro de Usuários

### Projeto Final Caixa Verso - ADA 
*API Restfull desenvolvida em Minimal API .Net* para gerenciamento de cadastro de usuários, projeto final do Curso Caixa Verso - ADA Backend C#.

#### INFORMAÇÕES IMPORTANTES:

- Os horários retornados nas chamadas estão em UTC.
- A política de Cors está configurada para aceitar os seguinte origem externa:
-- ```"https://brunotrbr.github.io"```
-- Para incluir outras origens, basta adicionar a URL no array ```AllowedOrigins``` no ```appsettings.json```.

- A Collection do Postman com os endoints para teste está salva na pasta docs, assim como o Swagger Json.
- **Extra -** Banco de dados em SQLight implementado localmente, bastando rodar o projeto uma primeira vez para ele criar o banco, já com dados de exemplo.

#### QUESTÕES DO PROJETO:

**1-** Porque a senha Hash é diferente de Criptografia?
    ***Resp:*** *O ```Hash``` é um processo irreversível, ou seja, não permite decodificar a senha e chegar no valor original. No ato do login a API compara o hash gerado com o salvo no banco. Isso impede de recuperar a senha, obrigando o usuário a  gravar uma nova, em caso de esquecimento. Já a ```Criptografia``` usa uma estratégia de chave para cifrar e decifrar o texto, o que torna o processo reversível, mas menos seguro em caso de ataques.*

**2-** Como foi feita a lógica de medir o tempo da requisição?
    ***Resp:*** *Utilizando a biblioteca ```StopWatch``` de ```System.Diagnostics``` do .Net. Cada endpoint chama o método ```StartNew()``` ao iniciar a chamada e o ```Stop()``` ao retornar, salvando o tempo da requisição em ```ms``` no campo ```"tempo_da_resposta"``` no body da resposta, também olhando as mensagem no console no editor.*

**3-** Como validar o funcionamento do Filtro e do Middleware?
***Resp:*** *Para validar o ```ApiKeyEndpointFilter```, chamar qualquer endpoint sem informar o ```x-api-key``` no header da requisição (Listar Usuários - 401 - Sem Token na collection do Postman). Para validar o ```RequisicaoIdConfigMiddleware```, basta checar a presença do campo ```x-request-id``` no header da resposta, injetado pelo middleware no início da requisição.*

## Tecnologias Utilizadas

* **.NET 10** Minimal APIs;
* **OpenAPI / Swagger UI** Documentação interativa

---

## Pré-requisitos

Antes de começar, certifique-se de ter instalado em sua máquina:
* [.NET SDK 10+](https://microsoft.com)
* Um editor de código (VS Code com C# Dev Kit, Visual Studio 2022+ ou JetBrains Rider)

---

## 🚀 Como Executar o Projeto

### 1. Clonar o repositório
```bash
git clone https://github.com/mafeal/Projeto_Final_API_Usuarios.git
cd Projeto_Final_API_Usuarios
```

### 2. Aplicar Migrations (Banco de Dados)
**Nota:** *As migrations rodam automaticamente na primeira vez que der ```dotnet run```.*

### 3. Executar a aplicação
```bash
dotnet run --project Projeto_Final_API_Usuarios.csproj
```
A API estará disponível em `https://localhost:7168` (ou na porta indicada no console).

---

## Documentação da API (OpenAPI / Swagger)

Com a aplicação em execução em ambiente de desenvolvimento (`Development`), acesse a documentação interativa para testar os endpoints:

* **Swagger UI:** `https://localhost:7168/swagger/index.html`
* **Documento JSON OpenAPI:** `https://localhost:7168/openapi/v1.json`

### Autenticação nos testes
Para testar rotas protegidas, informe a API Key em "Authorize" no Swagger ou inclua o header abaixo nas requisições via Postman:
```http
X-Api-Key: "api_test_9f8e7d6c5b4a39281706f5e4d3c2b1a0"
```
***Obs:*** API Key válida em ambiente de desenvolvimento.

---

## 🛣️ Principais Endpoints

| Método | Rota | Descrição | Auth |
| :--- | :--- | :--- | :---: |
| `GET` | `/api/v1/usuarios` | Lista todos os usuários | ✅ |
| `GET` | `/api/v1/usuarios/{id}` | Busca um usuário específico por ID | ✅ |
| `POST` | `/api/v1/usuarios` | Cria um novo usuário | ✅ |
| `PUT` | `/api/v1/usuarios/{id}` | Atualiza um usuário existente | ✅ |
| `PATCH` | `/api/v1/usuarios/{id}` | Desativa sem excluir um usuário | ✅ |

---

## 📁 Estrutura do Projeto

```text
├── Projeto_Final_API_Usuarios/
│   ├── Constants/       # Constantes do projeto
│   ├── Dtos/            # Data Transfers Objects de entrada e saída da API
│   ├── Data/            # DbContext (EF Core)
│   ├── Endpoints/       # Definição das rotas agrupadas (MapGroup)
│   ├── Filters/         # Filtro que verifica a API Key nas requisições
│   ├── Middlewares/     # Middleware que insere o Request_ID no header da requisição para rastreamento das chamadas
│   ├── Migrations/      # Migrations de criação do banco (EF Core)
│   ├── Models/          # Entidades de persistência no banco
│   ├── Repositories/    # Métodos de consulta e persistência no banco de dados
│   ├── Services/        # Métodos que gerenciam as regras de negócio
│   ├── appsettings.json # Configurações da aplicação
│   └── Program.cs       # Configuração da API e da pipeline de execução
└── tests/               # Testes unitários e de integração
```

---

## 🧪 Executando os Testes

Para rodar a suíte de testes automatizados:
```bash
dotnet test
```