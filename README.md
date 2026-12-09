# Projeto de Estudo: DDD com .NET 6

API em **C# / ASP.NET Core (.NET 6)** criada para praticar **Domain-Driven Design (DDD)** e arquitetura em camadas, com **testes unitários** em todas as camadas e persistência em **Azure Table Storage**.

O domínio é um mini sistema de **vendas**: cadastro de usuários e produtos, registro de vendas com controle de estoque e consulta de detalhes.

---

## O que este projeto pratica

- Separação em camadas (Host → Application → Domain → Infra) com dependências apontando para o domínio
- Injeção de dependência nativa do ASP.NET Core (`AddScoped`)
- Regras de negócio isoladas na camada de **Domain** (ex.: validação de CPF, verificação de estoque antes de concluir a venda)
- **DTOs** e conversores (`Mapping`) para não expor o modelo de domínio na API
- Padrão **Repository** sobre o Azure Table Storage
- Testes unitários com **NUnit**, **Moq**, **AutoFixture** e **FluentAssertions**

---

## Arquitetura

```
Modelo.Host                  → Controllers (API REST)
   │
Modelo.Application           → Casos de uso, DTOs, Enums de ação, Conversores
   │
Modelo.Domain                → Models, Services (regras de negócio), Interfaces dos repositórios
   │
Modelo.Infra.Data            → Repositories, Entities (Azure Table Storage)

Modelo.Share                 → Constantes e mensagens compartilhadas
Utilities                    → Utilitários (ex.: validação e padronização de CPF)
```

| Camada | Projeto | Responsabilidade |
|--------|---------|------------------|
| Apresentação | `Modelo.Host` | Expõe os endpoints e configura a injeção de dependência |
| Aplicação | `Modelo.Application` | Recebe a mensagem, decide a ação e orquestra o domínio |
| Domínio | `Modelo.Domain` | Regras de negócio e contratos (interfaces) |
| Infraestrutura | `Modelo.Infra.Data` | Acesso a dados no Azure Table Storage |

---

## Endpoints

Cada recurso tem **um único endpoint `POST`**. A operação é escolhida pelo campo `Acao` da mensagem enviada.

| Rota | Ações disponíveis |
|------|-------------------|
| `POST /api/usuario` | `CadastrarUsuario`, `BuscarUsuario` |
| `POST /api/produto` | `CadastrarProduto`, `ObterProduto`, `ObterTodosProdutos` |
| `POST /api/venda` | `CadastrarVenda`, `ObterDetalhesVenda`, `ObterTodasVendas` |

Exemplo de retorno de sucesso:

```json
{ "mensagemRetorno": "Cadastro realizado com sucesso." }
```

Se algum produto da venda não tiver estoque suficiente, a venda não é registrada e a API retorna a mensagem de erro correspondente.

---

## Testes

Projetos de teste por camada:

- `Modelo.Application.UnitTests`: serviços de aplicação e conversores
- `Modelo.DomainTest`: regras de negócio (usuário, produto e venda)
- `Modelo.Infra.Data.UnitTests`: repositórios, incluindo cenários de exceção

```bash
dotnet test
```

---

## Como executar

**Pré-requisitos:** [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) e uma conta do **Azure Storage** (ou o emulador **Azurite**). Os testes de `AzureRepository` acessam o storage de verdade e exigem a variável abaixo.

```bash
git clone https://github.com/manu4566/-dotnet-ddd-vendas-api.git dotnet-ddd-vendas-api
cd dotnet-ddd-vendas-api

dotnet restore
dotnet run --project Modelo.Host
```

A API sobe em `https://localhost:7056` (ou `http://localhost:5056`).

> **Configuração do Azure:** a connection string é lida da variável de ambiente `AZURE_STORAGE_CONNECTION_STRING`. Nunca versione chaves de acesso no repositório.

```bash
# PowerShell
$env:AZURE_STORAGE_CONNECTION_STRING = "<sua-connection-string>"

# Bash
export AZURE_STORAGE_CONNECTION_STRING="<sua-connection-string>"
```

Para desenvolvimento local, também funciona com o emulador Azurite: `UseDevelopmentStorage=true`.

---

## Tecnologias

![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_6-512BD4?style=flat&logo=dotnet&logoColor=white)
![Azure](https://img.shields.io/badge/Azure_Table_Storage-0078D4?style=flat&logo=microsoftazure&logoColor=white)
![NUnit](https://img.shields.io/badge/NUnit-25A162?style=flat)

---

## Status

Projeto de **estudo**, focado em arquitetura e testes. Melhorias que ainda faria: usar `IConfiguration`/Options pattern na configuração do Azure, adicionar Swagger e padronizar o tratamento de erros.

---

Autora: [Emanuela](https://github.com/manu4566)
