AccelerateDevGHCopilot - Sistema de Biblioteca (Console)

Visao geral
- Este projeto e uma aplicacao em .NET para gerenciamento de biblioteca via console.
- O sistema permite buscar leitores, consultar emprestimos, renovar associacao, devolver/prorrogar emprestimos e consultar disponibilidade de livros.
- A solucao esta estruturada em camadas (Core, Infrastructure, Console e Tests).

Arquitetura
- Library.ApplicationCore
	- Regras de negocio, entidades, enums e contratos (interfaces).
	- Ex.: servicos de emprestimo e renovacao.
- Library.Infrastructure
	- Persistencia em JSON e implementacoes de repositorio.
	- Carrega e salva dados de arquivos na pasta Json.
- Library.Console
	- Interface de usuario em linha de comando.
	- Fluxo de estados, menus e entradas do usuario.
- UnitTests
	- Testes unitarios para regras de negocio.

Principais funcionalidades
- Busca de leitores por nome.
- Listagem de leitores encontrados e selecao por indice.
- Visualizacao de detalhes do leitor e seus emprestimos.
- Renovacao da associacao do leitor.
- Devolucao de livro emprestado.
- Prorrogacao de emprestimo (quando permitido pelas regras).
- Busca de livro por titulo e exibicao de disponibilidade.

Fluxo do console (resumo)
1. Estado inicial: busca de leitor.
2. Resultado da busca: selecionar leitor, nova busca, buscar livros ou sair.
3. Detalhes do leitor: selecionar emprestimo, renovar associacao, nova busca, buscar livros ou sair.
4. Detalhes do emprestimo: devolver, prorrogar, nova busca ou sair.

Dados e arquivos JSON
- Caminhos configurados em:
	- AccelerateDevGHCopilot/src/Library.Console/appSettings.json
- Arquivos atualmente utilizados:
	- Json/Autores.json
	- Json/Livros.json
	- Json/ItensLivro.json
	- Json/Leitores.json
	- Json/Emprestimos.json

Como executar
1. Requisitos
	- SDK .NET (versao compativel com net9.0 do projeto).
2. Restaurar e compilar
	- dotnet build AccelerateDevGHCopilot.sln
3. Executar aplicacao de console
	- dotnet run --project AccelerateDevGHCopilot/src/Library.Console/Library.Console.csproj

Como rodar testes
- dotnet test AccelerateDevGHCopilot/tests/UnitTests/UnitTests.csproj

Dependencias principais
- Microsoft.Extensions.DependencyInjection
- Microsoft.Extensions.Configuration
- Microsoft.Extensions.Configuration.Json
- xUnit (testes)
- NSubstitute (mocks nos testes)

Regras de negocio relevantes (resumo)
- Renovacao de associacao:
	- Nao permite renovar com muita antecedencia.
	- Nao permite renovar se houver emprestimo vencido e nao devolvido.
- Prorrogacao de emprestimo:
	- Nao permite prorrogar emprestimo ja devolvido.
	- Nao permite prorrogar emprestimo vencido.
	- Nao permite prorrogar se associacao do leitor estiver expirada.

Tratamento de erros conhecido
- Existem warnings de nulidade em alguns pontos do ConsoleApp (nullable reference warnings).
- A aplicacao compila e os testes passam, mas recomenda-se evoluir a validacao de null para robustez adicional.

Historico recente importante
- Fluxo de busca de livros foi ajustado para retornar ao estado de origem e evitar NullReferenceException quando a busca e chamada sem leitor selecionado.

Estrutura resumida de pastas
- AccelerateDevGHCopilot/
	- src/
		- Library.ApplicationCore/
		- Library.Infrastructure/
		- Library.Console/
	- tests/
		- UnitTests/

Observacoes
- O projeto esta funcional (build e testes verdes no ultimo ciclo de validacao).
- Para contribuicoes, mantenha as camadas separadas e atualize testes sempre que alterar regra de negocio.