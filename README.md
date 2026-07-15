# Cronos API

Back-end do **Cronos**, um app de cronograma de estudos para concursos. Expõe a API REST consumida pelo front-end [Cronos-Front](../Cronos-Front), com metas, matérias, cronograma-base (molde semanal), sessões de estudo e dashboard de progresso (streak, pendências, heatmap).

Construído em **C# / .NET 8**, seguindo **Clean Architecture**, princípios **SOLID** e o padrão **MVC** (ASP.NET Core Web API com controllers), pronto para rodar contra o **Supabase** (PostgreSQL gerenciado + Auth) via **Npgsql** e **EF Core Migrations**.

## Stack

- **.NET 8** / ASP.NET Core Web API (MVC — controllers, sem minimal APIs)
- **Entity Framework Core 8** + **Npgsql** (provider PostgreSQL, compatível com Supabase)
- **JWT Bearer Authentication** validando os tokens emitidos pelo **Supabase Auth**
- **Swagger / OpenAPI** (Swashbuckle) com suporte a Bearer token
- **EF Core Migrations** para versionar o schema (tabelas e colunas em português no Postgres)

## Arquitetura

Clean Architecture em 4 projetos, com a regra de dependência sempre apontando para dentro (`Domain` não depende de nada; `Api` depende de todos):

```
Cronos-Back/
  Cronos.sln
  src/
    Cronos.Domain/          # Núcleo — não depende de nenhum outro projeto
      Entities/               # Goal, Subject, TemplateItem, StudySession
      Enums/                  # SessionStatus
      Repositories/           # Interfaces (IGoalRepository, IUnitOfWork, ...) — DIP
      Services/               # Regras de negócio puras: StreakCalculator, DayStatusCalculator, PendingSessionsCalculator
      Common/                 # BaseEntity

    Cronos.Application/      # Casos de uso — depende só de Domain
      DTOs/                   # Records de request/response
      Interfaces/             # IGoalService, ISubjectService, IStudySessionService, IDashboardService, ...
      Services/               # Implementações — orquestram repositórios + regras de domínio
      Common/                 # ICurrentUserService (abstrai o usuário autenticado), MappingExtensions, NotFoundException

    Cronos.Infrastructure/   # Detalhes técnicos — depende de Domain + Application
      Persistence/             # CronosDbContext, EntityTypeConfigurations, Migrations
      Repositories/            # Implementações EF Core dos repositórios + UnitOfWork
      Auth/                    # CurrentUserService (lê o claim "sub" do JWT do Supabase)

    Cronos.Api/               # Camada MVC — depende de tudo
      Controllers/             # GoalsController, SubjectsController, TemplateItemsController, StudySessionsController, DashboardController
      Middleware/               # ExceptionHandlingMiddleware
      Program.cs                # Composition root: DI, JWT, CORS, Swagger
```

Princípios aplicados:

- **SRP** — cada `*Service` cuida de uma entidade; cálculos de negócio (streak, pendências, status do dia) vivem em `Domain.Services` como funções puras e testáveis isoladamente.
- **DIP** — `Application` só conhece interfaces (`IGoalRepository`, `ICurrentUserService`); `Infrastructure` fornece as implementações concretas (EF Core, JWT claims). Trocar de Supabase/Postgres para outro provedor exige mudar apenas `Cronos.Infrastructure`.
- **OCP** — novas entidades/casos de uso seguem o mesmo padrão (`IRepository<T>` genérico + repositório específico) sem alterar o que já existe.
- **Multi-tenant por padrão** — toda entidade herda `UserId` de `BaseEntity`; todo repositório exige `userId` explícito em cada query, então é impossível um endpoint vazar dados entre usuários por descuido.

## Autenticação (Supabase)

A API não gerencia login — o **Supabase Auth** (client-side, no front-end) emite o JWT, e a API apenas **valida** esse token:

- O token é assinado com HS256 usando o **JWT Secret** do projeto Supabase (Project Settings → API → JWT Settings).
- O claim `sub` do token (id do usuário no Supabase) é usado como `UserId` em todas as consultas — ver `Cronos.Infrastructure/Auth/CurrentUserService.cs`.
- Todos os endpoints exigem `Authorization: Bearer <token>`, exceto `GET /api/health`.

## Configuração

Nenhum segredo fica no repositório. Configure localmente com `dotnet user-secrets` (já inicializado no projeto `Cronos.Api`):

```bash
cd src/Cronos.Api

dotnet user-secrets set "ConnectionStrings:Supabase" "Host=db.<project-ref>.supabase.co;Port=5432;Database=postgres;Username=postgres;Password=<db-password>;SSL Mode=Require;Trust Server Certificate=true"
dotnet user-secrets set "Supabase:Url" "https://<project-ref>.supabase.co"
dotnet user-secrets set "Supabase:JwtSecret" "<jwt-secret-do-projeto>"
```

Onde encontrar cada valor no dashboard do Supabase:

| Configuração | Onde encontrar |
|---|---|
| `ConnectionStrings:Supabase` | Project Settings → Database → Connection string (URI) |
| `Supabase:Url` | Project Settings → API → Project URL |
| `Supabase:JwtSecret` | Project Settings → API → JWT Settings → JWT Secret |

Em produção, defina as mesmas chaves como variáveis de ambiente (`ConnectionStrings__Supabase`, `Supabase__Url`, `Supabase__JwtSecret`) no serviço de hospedagem — nunca em `appsettings.json`.

## Como rodar

Pré-requisitos: **.NET 8 SDK** e um projeto Supabase (ou qualquer Postgres acessível).

```bash
dotnet restore
dotnet build
```

### Aplicar as migrations (popular o banco)

O schema é criado via **EF Core Migrations** — nada de scripts SQL manuais. As tabelas e colunas ficam em português (o C# continua em inglês; só o nome físico no Postgres é traduzido via `IEntityTypeConfiguration`):

| Tabela | Entidade | Colunas |
|---|---|---|
| `metas` | `Goal` | `id`, `usuario_id`, `nome`, `descricao`, `data_meta`, `fixada`, `criado_em`, `atualizado_em` |
| `materias` | `Subject` | `id`, `usuario_id`, `meta_id`, `nome`, `nome_curto`, `cor`, `peso`, `questoes_respondidas`, `criado_em`, `atualizado_em` |
| `itens_cronograma` | `TemplateItem` | `id`, `usuario_id`, `materia_id`, `dia_semana`, `horario`, `duracao_minutos`, `criado_em`, `atualizado_em` |
| `sessoes_estudo` | `StudySession` | `id`, `usuario_id`, `materia_id`, `data`, `data_original`, `horario`, `duracao_minutos`, `status`, `observacao`, `criado_em`, `atualizado_em` |

```bash
dotnet tool install --global dotnet-ef   # se ainda não tiver

dotnet ef database update \
  --project src/Cronos.Infrastructure \
  --startup-project src/Cronos.Infrastructure \
  --connection "<sua-connection-string-do-supabase>"
```

Isso cria as 4 tabelas acima vazias — sem dados de exemplo. Cada usuário cadastra suas próprias metas e matérias pelo app.

Para criar uma nova migration depois de alterar entidades:

```bash
dotnet ef migrations add NomeDaMigration \
  --project src/Cronos.Infrastructure \
  --startup-project src/Cronos.Infrastructure \
  --output-dir Persistence/Migrations
```

### Subir a API

```bash
dotnet run --project src/Cronos.Api
```

Swagger disponível em `https://localhost:<porta>/swagger` (ambiente Development).

## Endpoints

Todos sob `/api`, autenticados com `Authorization: Bearer <token-supabase>` (exceto `/api/health`):

| Recurso | Rotas |
|---|---|
| Metas | `GET/POST /api/goals`, `GET/PUT/DELETE /api/goals/{id}`, `POST /api/goals/{id}/pin` |
| Matérias | `GET /api/subjects?goalId=`, `POST /api/subjects`, `PUT/DELETE /api/subjects/{id}`, `POST /api/subjects/{id}/questions/increment\|decrement` |
| Cronograma-base | `GET /api/templateitems?goalId=`, `POST /api/templateitems`, `DELETE /api/templateitems/{id}`, `POST /api/templateitems/replicate` |
| Sessões de estudo | `GET /api/studysessions?from=&to=`, `GET /api/studysessions/day/{date}`, `GET /api/studysessions/subject/{id}`, `GET /api/studysessions/pending`, `POST .../toggle`, `PUT .../note`, `POST .../reschedule`, `POST .../dismiss` |
| Dashboard | `GET /api/dashboard?goalId=` — streak, streak parcial, contagem regressiva, pendências, horas por matéria, heatmap de 14 dias |
| Health check | `GET /api/health` (anônimo) |

## Status

Backend funcional com fluxo completo: CRUD de metas/matérias, montagem do cronograma-base, geração de sessões (replicação até uma data), toggle/nota/reagendar/desistir de sessões e dashboard agregando streak/pendências/estatísticas — todos os cálculos de negócio (streak, status do dia, pendências) implementados como regras de domínio puras e cobrindo o mesmo comportamento do protótipo original. Falta apenas: testes automatizados e políticas de Row Level Security no Supabase (a API já isola por `UserId` na camada de aplicação, mas RLS no Postgres é a defesa em profundidade recomendada antes de produção).
