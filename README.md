# CleanArchDapper

Projeto de exemplo em .NET que demonstra a aplicação da Arquitetura Limpa (Clean Architecture) usando Dapper para acesso a dados.

Principais características:
- Arquitetura em camadas: `CleanArchDapper.Api`, `CleanArchDapper.Application`, `CleanArchDapper.Domain`, `CleanArchDapper.Infrastructure`.
- Uso de Dapper para consultas leves e mapeamento direto com SQL.
- Exemplo de serviço/controle para gerenciamento de produtos (`ProdutoController`).

Estrutura do repositório:
- `CleanArchDapper/` - Projeto Web API e configurações.
- `CleanArchDapper.Application/` - Serviços de aplicação, DTOs e mappers.
- `CleanArchDapper.Domain/` - Entidades de domínio e interfaces de repositório.
- `CleanArchDapper.Infrastructure/` - Implementação de repositórios e configurações de infra.

Pré-requisitos:
- .NET SDK (versão compatível com o projeto).

Como executar:
1. Restaurar dependências e compilar: `dotnet restore` e `dotnet build` na raiz da solução.
2. Executar a API: `dotnet run --project CleanArchDapper/CleanArchDapper.Api.csproj`.

Endpoints principais:
- `GET /WeatherForecast` - Exemplo gerado pelo template.
- Rotas relacionadas a produtos implementadas em `Controllers/ProdutoController.cs`.

Como contribuir:
- Abra uma issue ou envie um pull request com melhorias ou correções.

Autor: Exemplo educacional

