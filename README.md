# FrameFlow.Auth

Serviço de autenticação do FrameFlow. Implementa o **cadastro de usuários** (H05) e o **login por e-mail e senha com emissão de JWT** (H06).

## Objetivo

Fornecer a API responsável pelo cadastro de usuários do FrameFlow, com validação das regras de domínio (e-mail, documento e senha), armazenamento seguro da senha (hash BCrypt) e garantia de unicidade de e-mail e documento.

> Não implementado nesta versão: refresh token, recuperação de senha, autorização de endpoints (H07) e AWS Lambda.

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

## Configuração JWT

| Chave | Descrição | Padrão |
| --- | --- | --- |
| `Jwt:SecretKey` | Chave de assinatura HMAC SHA-256. Obrigatória, com no mínimo 256 bits (32 bytes). | Nenhum |
| `Jwt:Issuer` | Emissor do token. | `FrameFlow.Auth` |
| `Jwt:Audience` | Audiência do token. | `FrameFlow.Auth` |
| `Jwt:ExpirationMinutes` | Validade do token em minutos. | `60` |

A `SecretKey` nunca deve ser versionada nem possuir fallback fixo. Configure-a com User Secrets:

```powershell
dotnet user-secrets set "Jwt:SecretKey" "<chave-com-no-minimo-32-caracteres>" --project src\FrameFlow.Auth.Api
```

Ou com variável de ambiente:

```powershell
$env:Jwt__SecretKey = "<chave-com-no-minimo-32-caracteres>"
```

Se a chave estiver ausente ou tiver menos de 32 bytes, a geração do token falha com `InvalidOperationException`.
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

## Endpoint de login

`POST /api/auth/login`

```http
POST /api/auth/login
Content-Type: application/json

{
  "login": "maria.silva@exemplo.com",
  "senha": "Senha@123"
}
```

O e-mail é normalizado com `Trim` e `ToLowerInvariant` antes da consulta.

Resposta de sucesso (`200 OK`):

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresIn": 3600
}
```

Claims do token: `sub` (identificador único do usuário), `email`, `jti` e `iat`. O token não contém CPF, senha ou hash.

## Possíveis retornos HTTP

| Status | Situação |
| --- | --- |
| `200 OK` | Login realizado com sucesso (`POST /api/auth/login`) |
| `201 Created` | Usuário cadastrado com sucesso (`POST /api/auth/register`) |
| `400 Bad Request` | Dados inválidos ou corpo da requisição inválido; no login, login ou senha ausentes |
| `401 Unauthorized` | Credenciais inválidas no login: e-mail inexistente, senha incorreta ou usuário inativo. A mensagem é sempre `E-mail ou senha inválidos.` |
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
