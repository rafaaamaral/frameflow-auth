# FrameFlow.Auth

Serviço de autenticação do FrameFlow. Implementa o **cadastro de usuários** (H05), o **login por e-mail e senha com emissão de JWT** (H06) e a **autorização de endpoints com JWT Bearer** (H07).

## Objetivo

Fornecer a API responsável pelo cadastro de usuários do FrameFlow, com validação das regras de domínio (e-mail, documento e senha), armazenamento seguro da senha (hash BCrypt) e garantia de unicidade de e-mail e documento.

> Não implementado nesta versão: refresh token, recuperação de senha, roles/permissões granulares e AWS Lambda.

## Tecnologias

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core com Npgsql (PostgreSQL)
- BCrypt.Net (hash de senha)
- Swagger (apenas em `Development`)
- Autenticação: JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- Testes: xUnit, Moq, coverlet e `WebApplicationFactory`

## Arquitetura e organização

```
FrameFlow.Auth.slnx
src/
  FrameFlow.Auth.Domain           Entidades, value objects (Email, Documento) e exceções de domínio
  FrameFlow.Auth.Application      Casos de uso (UsuarioService), DTOs, interfaces de repositório e exceções de aplicação
  FrameFlow.Auth.Infrastructure   EF Core (AppDbContext, configurações, migrations), repositórios e registro de DI
  FrameFlow.Auth.Api              Controllers, autenticação JWT Bearer, middleware de tratamento de erros e Program.cs
tests/
  FrameFlow.Auth.UnitTests        Testes unitários de Domain e Application (sem banco de dados)
  FrameFlow.Auth.IntegrationTests Testes de integração da API com WebApplicationFactory (sem PostgreSQL)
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

Se a chave estiver ausente ou tiver menos de 32 bytes, a aplicação falha na inicialização com `InvalidOperationException`. Não existe chave padrão ou fallback.

### Validação do token (H07)

O pipeline de autenticação (`AddJwtAuthentication` em `Api/DependencyInjection/JwtAuthenticationRegistration.cs`) valida:

- assinatura com a `Jwt:SecretKey`, restrita ao algoritmo **HS256**;
- emissor (`Jwt:Issuer`) e audiência (`Jwt:Audience`);
- expiração (`exp` obrigatório), com `ClockSkew` igual a `TimeSpan.Zero`.

As claims são preservadas com seus nomes originais (`sub`, `email`, `jti`, `iat`). O usuário autenticado é identificado pela claim `sub`.

## Autenticação e autorização

Os endpoints `POST /api/auth/register` e `POST /api/auth/login` são públicos (`[AllowAnonymous]`). Os demais endpoints exigem `[Authorize]`.

### Endpoint `GET /api/auth/me`

Retorna os dados básicos do usuário autenticado, identificado pela claim `sub`. A resposta nunca contém senha ou hash.

```http
GET /api/auth/me
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

Resposta de sucesso (`200 OK`):

```json
{
  "uniqueCode": "3f2b8c1e-5a4d-4e8f-9b7a-1c2d3e4f5a6b",
  "nome": "Maria Silva",
  "login": "maria.silva@exemplo.com",
  "documento": "11144477735"
}
```

### Utilizando o botão Authorize no Swagger

Em `Development`, acesse `/swagger`, clique em **Authorize**, informe o token no campo de valor (por exemplo, `eyJhbGciOi...`) e confirme. O Swagger envia o cabeçalho `Authorization: Bearer <token>` nas requisições seguintes. Obtenha o token pelo `POST /api/auth/login`.

### Exemplo de requisição autenticada

```powershell
$token = (Invoke-RestMethod -Method Post -Uri http://localhost:5000/api/auth/login -ContentType 'application/json' -Body '{"login":"maria.silva@exemplo.com","senha":"Senha@123"}').accessToken
Invoke-RestMethod -Uri http://localhost:5000/api/auth/me -Headers @{ Authorization = "Bearer $token" }
```

### Orientações para o FrameFlow.Video.Api

O FrameFlow.Video.Api deve validar os tokens emitidos pelo FrameFlow.Auth usando os mesmos parâmetros:

- `Issuer` e `Audience` iguais aos configurados em `Jwt` no FrameFlow.Auth;
- a mesma `SecretKey` (HS256), entregue por user secrets, variável de ambiente ou cofre de segredos, nunca versionada;
- `ClockSkew` igual a `TimeSpan.Zero`, validação de `exp` obrigatória e `ValidAlgorithms` restrito a `HS256`;
- identificação do usuário pela claim `sub` (`MapInboundClaims = false` para manter o nome original).

O FrameFlow.Video.Api não deve emitir tokens nem acessar a base do FrameFlow.Auth.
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
| `200 OK` | Usuário autenticado retornado com sucesso (`GET /api/auth/me`) |
| `401 Unauthorized` | `GET /api/auth/me` sem token, com token expirado, assinatura, emissor ou audiência inválidos |
| `404 Not Found` | `GET /api/auth/me` com token válido cujo `sub` não corresponde a um usuário cadastrado |
| `409 Conflict` | E-mail ou documento já cadastrado (verificação prévia ou violação de unicidade no PostgreSQL) |
| `500 Internal Server Error` | Erro inesperado no servidor |

Os erros de negócio retornam o corpo no formato `ProblemDetails`.

## Testes

```powershell
dotnet test tests\FrameFlow.Auth.UnitTests\FrameFlow.Auth.UnitTests.csproj
```

Testes de integração (autenticação e autorização, sem PostgreSQL):

```powershell
dotnet test tests\FrameFlow.Auth.IntegrationTests\FrameFlow.Auth.IntegrationTests.csproj
```

Com coleta

```powershell
dotnet test tests\FrameFlow.Auth.UnitTests\FrameFlow.Auth.UnitTests.csproj --collect:"XPlat Code Coverage" --results-directory .\TestResults
```

Os testes unitários não dependem do PostgreSQL; o repositório é substituído por mocks (Moq).

## Build

```powershell
dotnet build FrameFlow.Auth.slnx
```
