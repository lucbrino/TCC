# Sistema de Aluguel de Itens de Buffet — Estrutura do Backend

## Contexto

Projeto de TCC: backend em C# (ASP.NET Core Web API) para um sistema de aluguel de itens de buffet. Apenas a administradora usará o sistema. A estrutura deve estar **pronta para receber**:
- As credenciais/connection string do banco de dados
- As classes de entidade que serão modeladas pelo colega responsável pelo banco

## Arquitetura Proposta — Clean Architecture

O projeto será organizado em **4 camadas** (cada uma um projeto `.csproj` separado dentro de uma solution `.sln`):

```
BuffetRental.API          → Controllers REST, Auth JWT, Swagger, DI, Program.cs
    ↓
BuffetRental.Application  → Serviços de negócio, DTOs, Interfaces de Serviço
    ↓
BuffetRental.Domain       → Entidades do domínio (placeholder), Interfaces de Repositório, Enums
    ↑
BuffetRental.Infrastructure → DbContext, Repositórios, EF Core
```

| Camada | Responsabilidade |
|---|---|
| **BuffetRental.API** | Controllers REST, configuração de autenticação JWT, Swagger, injeção de dependência, `Program.cs` |
| **BuffetRental.Application** | Serviços de negócio, DTOs, interfaces de serviço, validações |
| **BuffetRental.Domain** | Entidades do domínio (placeholder), interfaces de repositório, enums |
| **BuffetRental.Infrastructure** | `DbContext`, implementação dos repositórios, migrations do EF Core |

---

## Funcionalidades Contempladas na Estrutura

A estrutura terá **controllers, serviços e repositórios stub** para cada funcionalidade:

| Funcionalidade | Controller | Service | Repository |
|---|---|---|---|
| Autenticação (Login) | `AuthController` | `IAuthService` / `AuthService` | — |
| Cadastro de Clientes | `ClientesController` | `IClienteService` / `ClienteService` | `IClienteRepository` |
| Cadastro de Itens | `ItensController` | `IItemService` / `ItemService` | `IItemRepository` |
| Orçamento | `OrcamentosController` | `IOrcamentoService` / `OrcamentoService` | `IOrcamentoRepository` |
| Faturamento | `FaturamentosController` | `IFaturamentoService` / `FaturamentoService` | `IFaturamentoRepository` |

> **Nota:** Os corpos dos métodos nos services e repositories ficarão com `throw new NotImplementedException()` — prontos para serem preenchidos quando as entidades e o banco forem definidos.

---

## Detalhes Técnicos

### Autenticação
- **JWT Bearer Token** configurado no `Program.cs`
- `AuthController` com endpoint `POST /api/auth/login`
- Chave secreta e configurações JWT no `appsettings.json` (valores placeholder)
- Sem cadastro de usuário (apenas login da administradora)

### Banco de Dados
- **Entity Framework Core** referenciado no projeto `Infrastructure`
- `AppDbContext` criado mas **vazio** (sem `DbSet<>` — serão adicionados quando as entidades forem criadas)
- Connection string no `appsettings.json` com valor placeholder: `"Server=SEU_SERVIDOR;Database=SEU_BANCO;..."`
- Provider do EF Core: **SQL Server** (`Microsoft.EntityFrameworkCore.SqlServer`)

### Swagger / OpenAPI
- Configurado com suporte a autenticação JWT no header
- Disponível em `/swagger`

### CORS
- Configurado para aceitar qualquer origem em desenvolvimento (o colega do frontend vai precisar)

---

## Arquivos do Projeto

### Solution e Projetos

- `BuffetRental.sln` — Solution com os 4 projetos referenciados.

---

### BuffetRental.API

- `Program.cs` — Configuração completa: JWT Auth, Swagger, CORS, DI dos serviços e repositórios, EF Core.
- `appsettings.json` — Connection string (placeholder), configurações JWT (chave, issuer, audience), logging.
- `appsettings.Development.json` — Configurações de desenvolvimento.
- `Controllers/AuthController.cs` — Endpoint de login com geração de token JWT.
- `Controllers/ClientesController.cs` — CRUD de clientes (endpoints stub protegidos por `[Authorize]`).
- `Controllers/ItensController.cs` — CRUD de itens (endpoints stub protegidos por `[Authorize]`).
- `Controllers/OrcamentosController.cs` — Endpoints de orçamento (criar, listar, buscar por ID — stub protegidos por `[Authorize]`).
- `Controllers/FaturamentosController.cs` — Endpoints de faturamento (gerar a partir de orçamento, listar — stub protegidos por `[Authorize]`).
- `BuffetRental.API.csproj` — Projeto web com referências aos outros projetos e pacotes NuGet necessários.

---

### BuffetRental.Application

- `Interfaces/IClienteService.cs`
- `Interfaces/IItemService.cs`
- `Interfaces/IOrcamentoService.cs`
- `Interfaces/IFaturamentoService.cs`
- `Interfaces/IAuthService.cs`
  — Interfaces de serviço (contratos que os controllers usam).

- `Services/ClienteService.cs`
- `Services/ItemService.cs`
- `Services/OrcamentoService.cs`
- `Services/FaturamentoService.cs`
- `Services/AuthService.cs`
  — Implementações stub dos serviços.

- `DTOs/` — Pasta com DTOs de exemplo (LoginRequest, LoginResponse) — os demais DTOs serão criados quando as entidades forem definidas.
- `BuffetRental.Application.csproj`

---

### BuffetRental.Domain

- `Entities/` — Pasta vazia (aqui entrarão as entidades quando o colega modelar o banco).
- `Interfaces/IClienteRepository.cs`
- `Interfaces/IItemRepository.cs`
- `Interfaces/IOrcamentoRepository.cs`
- `Interfaces/IFaturamentoRepository.cs`
  — Interfaces de repositório (contratos vazios por enquanto, serão tipados quando as entidades existirem).

- `Enums/StatusOrcamento.cs` — Enum: Pendente, Aprovado, Recusado, Faturado.
- `Enums/StatusFaturamento.cs` — Enum: Aberto, Pago, Cancelado.
- `BuffetRental.Domain.csproj`

---

### BuffetRental.Infrastructure

- `Data/AppDbContext.cs` — DbContext vazio, pronto para receber os `DbSet<>` quando as entidades forem criadas.
- `Repositories/` — Pasta com implementações stub dos repositórios.
- `BuffetRental.Infrastructure.csproj` — Referências: EF Core, EF Core SqlServer, EF Core Tools.

---

### Arquivos Auxiliares

- `.gitignore` — Gitignore padrão para projetos .NET.
- `README.md` — Instruções de como configurar o projeto, incluir a connection string e adicionar as entidades.

---

## Questões em Aberto

1. **Banco de Dados**: Estou assumindo **SQL Server** como provider do Entity Framework Core. Seu colega vai usar SQL Server ou outro banco (PostgreSQL, MySQL)?

2. **Versão do .NET**: Vou usar **.NET 8** (LTS mais recente). Está ok ou precisa ser outra versão?

3. **Enums de Status**: Criei `StatusOrcamento` (Pendente, Aprovado, Recusado, Faturado) e `StatusFaturamento` (Aberto, Pago, Cancelado). Se quiser ajustar os valores, me avise.

---

## Verificação

### Build
```bash
dotnet build BuffetRental.sln
```
O projeto deve compilar sem erros, mesmo com os métodos `NotImplementedException`.

### Swagger
```bash
dotnet run --project BuffetRental.API
```
Acessar `https://localhost:5001/swagger` para verificar que todos os endpoints aparecem documentados.
