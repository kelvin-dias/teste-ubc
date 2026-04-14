# Desafio UBC

Aplicação completa para gerenciamento de estudantes com:

- WebAPI em .NET 8
- EF Core com banco em memória
- autenticação JWT
- front-end em React
- documentação Swagger
- testes automatizados de smoke

## Estrutura

```text
src/
  DesafioUbc.Api
  DesafioUbc.Web
tests/
  DesafioUbc.Api.Tests
docs/
  decisoes-arquitetura.md
```

## Requisitos

- .NET SDK 8 ou superior
- Node.js 20 ou superior
- npm 10 ou superior

## Credencial padrão

- Usuário: `admin`
- Senha: `123456`

## Executar a API

```powershell
dotnet restore DesafioUbc.slnx
dotnet run --project src\DesafioUbc.Api\DesafioUbc.Api.csproj
```

Endpoints úteis:

- API: `http://localhost:5095`
- Swagger: `http://localhost:5095/swagger`

## Executar o front-end

```powershell
Set-Location src\DesafioUbc.Web
npm install
npm run dev
```

Por padrão, o front consome `http://localhost:5095`. Se precisar mudar, ajuste `src\DesafioUbc.Web\.env.example` para um `.env`.

## Executar os testes automatizados

O projeto `tests\DesafioUbc.Api.Tests` foi implementado como um runner automatizado de smoke tests, validando:

- seed dos dados do CSV
- autenticação com usuário padrão
- geração do token JWT
- criação, atualização e exclusão de estudantes

Comandos:

```powershell
dotnet build src\DesafioUbc.Api\DesafioUbc.Api.csproj
dotnet build tests\DesafioUbc.Api.Tests\DesafioUbc.Api.Tests.csproj
dotnet run --project tests\DesafioUbc.Api.Tests\DesafioUbc.Api.Tests.csproj --no-build
```

## Endpoints implementados

- `POST /api/auth/login`
- `GET /api/students`
- `GET /api/students/{id}`
- `POST /api/students`
- `PUT /api/students/{id}`
- `DELETE /api/students/{id}`

Todos os endpoints de estudantes exigem autenticação Bearer JWT.

## Front-end

O front foi organizado com:

- `contextos` para autenticação
- `servicos` para integração HTTP
- `componentes` para formulário, tabela e feedback
- `paginas` para login e dashboard

## Observações

- Todos os métodos da solução foram nomeados em português, conforme solicitado.
- O seed da base em memória usa exatamente o CSV fornecido no desafio.
- O repositório local está pronto para versionamento, mas a publicação em um GitHub público depende das suas credenciais.
