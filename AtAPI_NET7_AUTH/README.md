# AtAPI — Banco SENAI (ASP.NET Core Web API + FrontEnd)

Projeto da atividade prática, compatível com **.NET 7** e com o modelo/regras apresentados no material.

## O que foi implementado

- ASP.NET Core Web API em .NET 7.
- Entity Framework Core + SQLite.
- FrontEnd em HTML, CSS e JavaScript.
- Swagger para testar os endpoints.
- JWT para proteger os endpoints de negócio.
- **Autenticação com criação de conta**: não existe mais usuário pré-definido.
- Senha armazenada somente como hash PBKDF2 com salt.
- Cadastro e login por e-mail e senha.
- R01: abertura de conta digital com status Em Análise, Aprovado ou Reprovado.
- R02: envio de PIX com validação de saldo, chave e status.
- R03: empréstimos com juros e parcelas.
- R04: CRUD de agência.
- R05: CRUD de carteira.
- R06: CRUD de cliente.

## Ambiente usado na sua máquina

O projeto foi ajustado para o SDK informado por você: **7.0.403**.

## Como executar

### Opção mais fácil

1. Extraia o ZIP.
2. Entre na pasta `AtAPI_NET7_AUTH`.
3. Dê dois cliques em `executar.bat`.

O script encerra uma instância antiga do `AtAPI.exe`, executa `dotnet restore`, `dotnet build` e depois inicia a API.

### Pelo terminal

Abra o Visual Studio Developer PowerShell e entre na pasta: 

```text
C:\Users\tarde.cetafaju\Downloads\AtAPI_NET7_AUTH\AtAPI_NET7_AUTH\AtAPI
```

Execute:

```powershell
dotnet restore
dotnet build
dotnet run --project AtAPI.csproj
```

O endereço configurado é:

```text
http://localhost:5288
```

Swagger:

```text
http://localhost:5288/swagger
```

## Autenticação

Na tela inicial existem as opções **Entrar** e **Criar conta**.

Primeiro clique em **Criar conta**, informe nome, e-mail e senha com pelo menos 6 caracteres. Depois a própria aplicação libera o acesso e guarda o JWT da sessão.

Também é possível sair e entrar novamente com o e-mail e a senha cadastrados.

No Swagger, use o botão **Authorize** e informe `Bearer SEU_TOKEN` para testar endpoints protegidos.

## Observação sobre a base SQLite

A aplicação usa `banco-senai.db`. O código cria a tabela de usuários automaticamente, inclusive para bases criadas por versões anteriores da atividade.

