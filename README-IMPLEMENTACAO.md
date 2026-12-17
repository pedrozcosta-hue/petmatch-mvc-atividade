# PetMatch MVC - implementação inicial

Projeto ajustado para ASP.NET Core MVC + Entity Framework Core + SQL Server, mantendo os modelos `Usuario` e `Animal` que já existiam.

## O que foi implementado

- Home pública com listagem dos quatro animais disponíveis mais recentes.
- Header com Início, Cadastro e Entrar funcionais. Adote, ONGs e Sobre permanecem apenas visuais.
- Cadastro de usuário comum, com validação de e-mail único e senha armazenada com hash.
- Login e logout por autenticação baseada em cookie.
- Redirecionamento do administrador para o painel administrativo e do usuário comum para a Home.
- Painel administrativo, listagem e edição de usuários e animais.
- Proteção das rotas administrativas com `[Authorize(Roles = "Admin")]`.

## Banco de dados

O projeto mantém o `PetMatchContext` e a conexão SQL Server já existentes. Configure `ConnectionStrings:PetMatch` em `appsettings.json` ou por variável de ambiente `ConnectionStrings__PetMatch`.

As tabelas `Usuario` e `Animal` precisam existir no banco com as colunas mapeadas pelo `PetMatchContext` original. O projeto não executa `EnsureCreated` automaticamente para não modificar um banco existente.

## Primeiro administrador

Configure antes de iniciar a aplicação:

- `Admin__Email`: e-mail do administrador inicial.
- `Admin__SenhaInicial`: senha inicial (mínimo recomendado: 12 caracteres).

Exemplo no terminal PowerShell:

```powershell
$env:Admin__Email="admin@petmatch.com"
$env:Admin__SenhaInicial="defina-uma-senha-forte"
dotnet run
```

Se o e-mail ainda não existir, o sistema cria a conta administrativa com senha em hash. Se já existir, o sistema promove essa conta para `Admin` e a ativa, sem substituir a senha existente. Depois da primeira inicialização, remova a variável de senha inicial do ambiente.

Também é possível promover manualmente uma conta existente alterando `TipoUsuario` para `Admin` e `Status` para `1` na tabela `Usuario`. Para contas existentes, a senha precisa estar armazenada no formato gerado pelo `PasswordHasher` para autenticar; senhas antigas em texto puro não são aceitas pelo novo login.

## Executar

1. Abra `petmatch-mvc.csproj` no Visual Studio ou entre na pasta pelo terminal.
2. Ajuste a connection string para seu SQL Server.
3. Configure o administrador inicial conforme acima.
4. Execute `dotnet restore` e `dotnet run`.

> Não foi possível executar `dotnet build` neste ambiente de geração porque o SDK do .NET não está instalado aqui. Portanto, valide a compilação no Visual Studio/ambiente local e confira se o banco contém as tabelas esperadas.
