# Stock Management System

Sistema web profissional para organizacao e controle de estoque, desenvolvido com ASP.NET Core MVC, Entity Framework Core, SQL Server e ASP.NET Core Identity.

## Visao geral

O projeto cobre o ciclo operacional e administrativo de estoque:

- autenticacao com perfis `Administrador`, `Operador de Estoque` e `Gestor`
- cadastro de categorias, produtos, fornecedores, unidades, localizacoes, motivos e tipos de ajuste
- controle de saldo por produto e por localizacao
- entradas, saidas, transferencias e ajustes manuais
- inventario fisico com divergencia, bloqueio de edicao e aprovacao para casos criticos
- dashboard executivo, relatorios e trilha de auditoria

## Arquitetura adotada

A solucao foi organizada em camadas com responsabilidades bem separadas:

- `StockManagementSystem.Domain`: entidades, enums, contratos e base do modelo
- `StockManagementSystem.Application`: DTOs, comandos, interfaces e servicos de negocio
- `StockManagementSystem.Infrastructure`: `DbContext`, configuracoes EF Core, repositórios, seed e migrations
- `StockManagementSystem.Web`: controllers MVC, Razor Views, middleware, helpers e viewmodels
- `StockManagementSystem.Tests`: testes xUnit das regras criticas

Decisoes tecnicas principais:

- controllers enxutos e regras centralizadas em services
- repositórios e `UnitOfWork` para persistencia e transacao
- Identity com login customizado em MVC e autorizacao por politicas
- auditoria registrada no backend para acoes sensiveis
- `DatabaseSeeder` para perfis, usuarios e dados iniciais realistas

## Tecnologias

- .NET 10
- ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server / LocalDB
- Razor Views + Bootstrap 5
- xUnit

## Estrutura de pastas

```text
StockManagementSystem/
├── StockManagementSystem.sln
├── StockManagementSystem.Domain/
├── StockManagementSystem.Application/
├── StockManagementSystem.Infrastructure/
│   └── Data/Migrations/
├── StockManagementSystem.Web/
│   ├── Controllers/
│   ├── Middlewares/
│   ├── Helpers/
│   ├── ViewModels/
│   ├── Views/
│   └── wwwroot/
└── StockManagementSystem.Tests/
```

## Modulos implementados

### Autenticacao e autorizacao

- login e logout com Identity
- seed de usuarios iniciais
- politicas de autorizacao por perfil

### Cadastros administrativos

- categorias
- produtos
- fornecedores
- unidades de medida
- localizacoes de estoque
- motivos de movimentacao
- tipos de ajuste
- parametros do sistema

### Estoque e movimentacao

- saldo por produto e localizacao
- entradas e reposicoes
- saidas com validacao de saldo
- transferencias entre localizacoes
- ajuste manual com justificativa e aprovacao quando necessario
- historico completo de movimentacoes

### Inventario

- abertura de inventario
- contagem por produto e localizacao
- divergencia entre saldo fisico e saldo do sistema
- finalizacao com bloqueio para edicao posterior
- aprovacao do gestor quando acima do limite configurado

### Gestao e auditoria

- dashboard com indicadores executivos
- relatorios filtraveis
- auditoria de login, cadastros, parametros, inventario e movimentacoes

## Regras de negocio principais

- produto inativo nao pode ser movimentado quando o parametro nao permitir
- produto bloqueado nao pode ser movimentado
- saida, perda, avaria e vencimento exigem saldo suficiente
- transferencia baixa a origem e incrementa o destino na mesma transacao
- ajuste manual exige tipo de ajuste
- ajustes criticos exigem justificativa e podem requerer aprovacao do gestor
- inventario finalizado nao pode ser alterado
- divergencias de inventario geram movimentacao de ajuste e historico
- quantidade disponivel e calculada como `QuantidadeAtual - QuantidadeReservada`
- fornecedores, categorias e produtos usam estrategia de exclusao logica no modelo

## Seed inicial

### Perfis

- `Administrador`
- `Operador de Estoque`
- `Gestor`

### Usuarios

- `admin@empresa.com` / `Estoque@123`
- `operador@empresa.com` / `Estoque@123`
- `gestor@empresa.com` / `Estoque@123`

### Dados base

- categorias: Alimentos, Bebidas, Limpeza, Higiene e Escritorio
- produtos de exemplo: Arroz, Feijao, Cafe, Acucar, Leite, Papel Higienico, Detergente, Sabao em Po, Agua Mineral e Copos Descartaveis
- fornecedores: Distribuidora Central, Atacado Prime e Suprimentos Brasil
- localizacoes: Almoxarifado A, Almoxarifado B, Prateleira Frente e Deposito Limpeza

## Banco de dados e migrations

A migration inicial foi gerada em:

- `StockManagementSystem.Infrastructure/Data/Migrations/20260319150438_InitialCreate.cs`

Para aplicar no SQL Server local:

```powershell
dotnet ef database update `
  --project .\StockManagementSystem.Infrastructure\StockManagementSystem.Infrastructure.csproj `
  --startup-project .\StockManagementSystem.Web\StockManagementSystem.Web.csproj `
  --context StockManagementDbContext
```

Para gerar uma nova migration futuramente:

```powershell
dotnet ef migrations add NomeDaMigration `
  --project .\StockManagementSystem.Infrastructure\StockManagementSystem.Infrastructure.csproj `
  --startup-project .\StockManagementSystem.Web\StockManagementSystem.Web.csproj `
  --context StockManagementDbContext `
  --output-dir Data\Migrations
```

## Como executar localmente

1. Abra a pasta `StockManagementSystem`.
2. Restaure os pacotes:

```powershell
dotnet restore .\StockManagementSystem.sln --configfile .\NuGet.Config
```

3. Aplique a migration:

```powershell
dotnet ef database update `
  --project .\StockManagementSystem.Infrastructure\StockManagementSystem.Infrastructure.csproj `
  --startup-project .\StockManagementSystem.Web\StockManagementSystem.Web.csproj `
  --context StockManagementDbContext
```

4. Execute a aplicacao web:

```powershell
dotnet run --project .\StockManagementSystem.Web\StockManagementSystem.Web.csproj
```

5. Acesse a URL informada pelo ASP.NET Core.

## Validacao executada

Comandos validados no ambiente:

```powershell
dotnet build .\StockManagementSystem.sln --no-restore -p:ContinuousIntegrationBuild=false
dotnet test .\StockManagementSystem.Tests\StockManagementSystem.Tests.csproj --no-restore -p:ContinuousIntegrationBuild=false
```

## Testes incluidos

- entrada de estoque
- saida com saldo suficiente
- bloqueio de saida com saldo insuficiente
- transferencia entre localizacoes
- calculo de saldo disponivel
- inventario com divergencia
- regra de produto bloqueado
- regra de produto inativo
- regra de ajuste com justificativa obrigatoria

## Melhorias futuras

- aprovacao explicita de ajustes criticos por workflow dedicado
- exportacao de relatorios para Excel e PDF
- reservas formais de estoque por requisicao
- controle de lote e validade por unidade
- notificacoes proativas para estoque minimo e produtos sem giro
