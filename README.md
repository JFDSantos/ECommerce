# ECommerce

Plataforma de e-commerce completa com backend .NET 10 (Clean Architecture) e frontend Angular 19.

## Stack

### Backend
| Tecnologia | Uso |
|---|---|
| .NET 10 / ASP.NET Core Web API | Framework principal |
| Entity Framework Core 10 | ORM (PostgreSQL) |
| ASP.NET Core Identity + JWT | Autenticação e autorização |
| MediatR | CQRS (Commands e Queries) |
| FluentValidation | Validação de comandos |
| Mapster | Mapeamento de DTOs |
| Serilog | Logging estruturado |
| Scalar (OpenAPI) | Documentação de APIs |
| xUnit + Moq + FluentAssertions | Testes unitários |
| Testcontainers | Testes de integração |

### Frontend
| Tecnologia | Uso |
|---|---|
| Angular 19 (Standalone Components) | Framework principal |
| Angular Signals | State management reativo |
| Angular Reactive Forms | Formulários |
| Tailwind CSS | Estilização |
| NSwag / openapi-generator | Clients tipados a partir do OpenAPI |

### Infraestrutura
| Tecnologia | Uso |
|---|---|
| Docker + Docker Compose | Containerização local |
| GitHub Actions | CI/CD |
| Azure App Service | Hospedagem da API |
| Azure Static Web Apps | Hospedagem do Angular |
| Azure Database for PostgreSQL | Banco de dados em produção |
| Azure Key Vault | Gerenciamento de secrets |
| Application Insights | Observabilidade |

---

## Arquitetura

```
ECommerce/
├── src/
│   ├── ECommerce.API            → ASP.NET Core Web API
│   ├── ECommerce.Application    → CQRS (Commands, Queries, Interfaces)
│   ├── ECommerce.Domain         → Entidades, Enums, Domain Events
│   └── ECommerce.Infrastructure → EF Core, Identity, Repositórios, Migrations
└── tests/
    └── ECommerce.Tests          → xUnit, Moq, FluentAssertions, Testcontainers
```

**Dependências entre camadas (Clean Architecture):**

```
API → Application → Domain
API → Infrastructure → Domain
Infrastructure → Application (implementa interfaces)
Tests → Domain + Application
```

---

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Node.js 22+](https://nodejs.org/) (para o frontend)

---

## Como executar localmente

### Backend + PostgreSQL via Docker

```bash
docker-compose up -d
```

A API estará disponível em `https://localhost:5001`.  
Documentação Scalar: `https://localhost:5001/scalar`.

### Executar apenas a API (sem Docker)

```bash
cd src/ECommerce.API
dotnet run
```

> Configure a connection string em `appsettings.Development.json` apontando para um PostgreSQL local.

### Testes

```bash
dotnet test
```

---

## Módulos

| Módulo | Descrição |
|---|---|
| **Catálogo** | Listagem, busca e filtros de produtos por categoria, preço e disponibilidade |
| **Carrinho** | Adicionar/remover itens, calcular total, persistência por usuário |
| **Checkout** | Endereço de entrega, seleção de pagamento, confirmação de pedido |
| **Pedidos** | Histórico e ciclo de vida: Pendente → Pago → Enviado → Entregue → Cancelado |
| **Área do Cliente** | Cadastro, login, perfil, endereços, histórico de pedidos |
| **Painel Admin** | CRUD de produtos/categorias, gestão de pedidos, relatórios |

---

## Autorização

| Role | Permissões |
|---|---|
| `Customer` | Catálogo, carrinho, checkout, histórico próprio |
| `Admin` | Tudo do Customer + gestão de produtos, categorias e pedidos |

---

## Geração de client HTTP (Angular ↔ API)

```bash
npx @openapitools/openapi-generator-cli generate \
  -i https://localhost:5001/openapi/v1.json \
  -g typescript-angular \
  -o src/app/api
```

---

## Princípios

- **Clean Architecture** — separação estrita entre camadas
- **CQRS** via MediatR — Commands e Queries isolados
- **SOLID** aplicado em todas as camadas
- **Fail-fast** — validação no boundary com FluentValidation
- **Segurança por design** — OWASP Top 10 considerado desde o início
