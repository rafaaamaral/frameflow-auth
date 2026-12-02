# FrameFlow.Auth

Serviço de autenticação do FrameFlow. Atualmente implementa apenas o **cadastro de usuários** (H05).

## Objetivo

Fornecer a API responsável pelo cadastro de usuários do FrameFlow, com validação das regras de domínio (e-mail, documento e senha), armazenamento seguro da senha (hash BCrypt) e garantia de unicidade de e-mail e documento.

> Não implementado nesta versão: login, emissão de JWT, autorização e AWS Lambda.

## Tecnologias

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core com Npgsql (PostgreSQL)
- BCrypt.Net (hash de senha)
- Swagger (apenas em `Development`)
- Testes: xUnit, Moq e coverlet

## Arquitetura e organização

```
FrameFlow.Auth.slnx
src/
  FrameFlow.Auth.Domain           Entidades, value objects (Email, Documento) e exceções de domínio
  FrameFlow.Auth.Application      Casos de uso (UsuarioService), DTOs, interfaces de repositório e exceções de aplicação
  FrameFlow.Auth.Infrastructure   EF Core (AppDbContext, configurações, migrations), repositórios e registro de DI
  FrameFlow.Auth.Api              Controllers, middleware de tratamento de erros e Program.cs
tests/
  FrameFlow.Auth.UnitTests        Testes unitários de Domain e Application (sem banco de dados)
```

Dependências: `Api` → `Application` e `Infrastructure`; `Infrastructure` → `Application`; `Application` → `Domain`.

## Pré-requisitos

- .NET SDK 10.0
- PostgreSQL em execução localmente
- `dotnet-ef` instalado (para aplicar migrations)
- Repositório de infraestrutura local **frameflow-infra**, responsável por subir o PostgreSQL. Siga as instruções daquele repositório antes de aplicar as migrations.

## Configuração

A connection string em `src/FrameFlow.Auth.Api/appsettings.Development.json` não contém credenciais reais:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=frameflow_auth;Username=<usuario>;Password=<definir via user-secrets>"
}
```

Defina a connection string real com User Secrets (não versionado):

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=frameflow_auth;Username=<usuario>;Password=<senha>" --project src\FrameFlow.Auth.Api
```

## Migrations

```powershell
dotnet ef database update --project src\FrameFlow.Auth.Infrastructure --startup-project src\FrameFlow.Auth.Api
```

## Executar a API

```powershell
dotnet run --project src\FrameFlow.Auth.Api
```

Em `Development`, o Swagger fica disponível em `/swagger`; fora desse ambiente não é exposto. O endpoint `/health` retorna o status da aplicação.

## Endpoint de cadastro

`POST /api/auth/register`

```http
POST /api/auth/register
Content-Type: application/json

{
  "nome": "Maria Silva",
  "login": "maria.silva@exemplo.com",
  "documento": "111.444.777-35",
  "senha": "Senha@123"
}
```

Regras aplicadas:

- `login` (e-mail): espaços nas extremidades são removidos e o valor é convertido para minúsculas; deve ser um e-mail válido e único.
- `documento`: CPF ou CNPJ válido, com ou sem máscara; armazenado somente com dígitos; deve ser único.
- `senha`: mínimo de 8 caracteres e máximo de 72 bytes em UTF-8; armazenada somente como hash BCrypt.
- `nome`: obrigatório.

Resposta de sucesso (`201 Created`):

```json
{
  "uniqueCode": "3f2b8c1e-5a4d-4e8f-9b7a-1c2d3e4f5a6b",
  "nome": "Maria Silva",
  "login": "maria.silva@exemplo.com",
  "documento": "11144477735"
}
```

A resposta nunca contém a senha nem o hash.

## Possíveis retornos HTTP

| Status | Situação |
| --- | --- |
| `201 Created` | Usuário cadastrado com sucesso |
| `400 Bad Request` | Dados inválidos (nome, e-mail, documento ou senha fora das regras) ou corpo da requisição inválido |
| `409 Conflict` | E-mail ou documento já cadastrado (verificação prévia ou violação de unicidade no PostgreSQL) |
| `500 Internal Server Error` | Erro inesperado no servidor |

Os erros de negócio retornam o corpo no formato `ProblemDetails`.

## Testes

```powershell
dotnet test tests\FrameFlow.Auth.UnitTests\FrameFlow.Auth.UnitTests.csproj
```

Com coleta de cobertura (relatório Cobertura em `TestResults`):

```powershell
dotnet test tests\FrameFlow.Auth.UnitTests\FrameFlow.Auth.UnitTests.csproj --collect:"XPlat Code Coverage" --results-directory .\TestResults
```

Os testes unitários não dependem do PostgreSQL; o repositório é substituído por mocks (Moq).

## Build

```powershell
dotnet build FrameFlow.Auth.slnx
```
