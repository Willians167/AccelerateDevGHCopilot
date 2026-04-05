using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.ApplicationCore.Enums;
using Library.Infrastructure.Data;
using Library.Console;

public class ConsoleApp
{
    EstadoConsole _currentState = EstadoConsole.BuscaLeitor;

    List<Leitor> matchingPatrons = new List<Leitor>();

    Leitor? selectedPatronDetails = null;
    Loan selectedLoanDetails = null!;

    IPatronRepository _patronRepository;
    ILoanRepository _loanRepository;
    ILoanService _loanService;
    IPatronService _patronService;
    JsonData _jsonData;

    public ConsoleApp(ILoanService loanService, IPatronService patronService, IPatronRepository patronRepository, ILoanRepository loanRepository, JsonData jsonData)
    {
        _patronRepository = patronRepository;
        _loanRepository = loanRepository;
        _loanService = loanService;
        _patronService = patronService;
        _jsonData = jsonData;
    }

    public async Task Executar()
    {
        while (true)
        {
            switch (_currentState)
            {
                case EstadoConsole.BuscaLeitor:
                    _currentState = await BuscaLeitor();
                    break;
                case EstadoConsole.ResultadoBuscaLeitor:
                    _currentState = await ResultadoBuscaLeitor();
                    break;
                case EstadoConsole.DetalhesLeitor:
                    _currentState = await DetalhesLeitor();
                    break;
                case EstadoConsole.DetalhesEmprestimo:
                    _currentState = await DetalhesEmprestimo();
                    break;
            }
        }
    }

    async Task<EstadoConsole> BuscaLeitor()
    {
        string searchInput = LerNomeLeitor();

        matchingPatrons = await _patronRepository.BuscarLeitores(searchInput);

        // Guard-style clauses for edge cases
        if (matchingPatrons.Count > 20)
        {
            Console.WriteLine("Mais de 20 leitores atendem à busca, informe um termo mais específico...");
            return EstadoConsole.BuscaLeitor;
        }
        else if (matchingPatrons.Count == 0)
        {
            Console.WriteLine("Nenhum leitor correspondente foi encontrado.");
            return EstadoConsole.BuscaLeitor;
        }

        Console.WriteLine("Leitores correspondentes:");
        ImprimirListaLeitores(matchingPatrons);
        return EstadoConsole.ResultadoBuscaLeitor;
    }

    static string LerNomeLeitor()
    {
        string? searchInput = null;
        while (String.IsNullOrWhiteSpace(searchInput))
        {
            Console.Write("Digite um texto para buscar leitores por nome: ");

            searchInput = Console.ReadLine();
        }
        return searchInput;
    }

    static void ImprimirListaLeitores(List<Leitor> matchingPatrons)
    {
        int patronNumber = 1;
        foreach (Leitor patron in matchingPatrons)
        {
            Console.WriteLine($"{patronNumber}) {patron.Nome}");
            patronNumber++;
        }
    }

    async Task<EstadoConsole> ResultadoBuscaLeitor()
    {
        AcoesComuns options = AcoesComuns.Selecionar | AcoesComuns.BuscarLeitores | AcoesComuns.Sair | AcoesComuns.BuscarLivros;
        AcoesComuns action = LerOpcoesEntrada(options, out int selectedPatronNumber);
        if (action == AcoesComuns.Selecionar)
        {
            if (selectedPatronNumber >= 1 && selectedPatronNumber <= matchingPatrons.Count)
            {
                var selectedPatron = matchingPatrons.ElementAt(selectedPatronNumber - 1);
                selectedPatronDetails = await _patronRepository.ObterLeitor(selectedPatron.Id)!;
                return EstadoConsole.DetalhesLeitor;
            }
            else
            {
                Console.WriteLine("Número de leitor inválido. Tente novamente.");
                return EstadoConsole.ResultadoBuscaLeitor;
            }
        }
        else if (action == AcoesComuns.Sair)
        {
            return EstadoConsole.Sair;
        }
        else if (action == AcoesComuns.BuscarLeitores)
        {
            return EstadoConsole.BuscaLeitor;
        }
        else if (action == AcoesComuns.BuscarLivros)
        {
            return await BuscarLivros(EstadoConsole.ResultadoBuscaLeitor);
        }

        throw new InvalidOperationException("An input option is not handled.");
    }

    static AcoesComuns LerOpcoesEntrada(AcoesComuns options, out int optionNumber)
    {
        AcoesComuns action;
        optionNumber = 0;
        do
        {
            Console.WriteLine();
            EscreverOpcoesEntrada(options);
            string? userInput = Console.ReadLine();

            action = userInput switch
            {
                "q" when options.HasFlag(AcoesComuns.Sair) => AcoesComuns.Sair,
                "s" when options.HasFlag(AcoesComuns.BuscarLeitores) => AcoesComuns.BuscarLeitores,
                "b" when options.HasFlag(AcoesComuns.BuscarLivros) => AcoesComuns.BuscarLivros,
                "m" when options.HasFlag(AcoesComuns.RenovarAssociacaoLeitor) => AcoesComuns.RenovarAssociacaoLeitor,
                "e" when options.HasFlag(AcoesComuns.ProrrogarLivroEmprestado) => AcoesComuns.ProrrogarLivroEmprestado,
                "r" when options.HasFlag(AcoesComuns.DevolverLivroEmprestado) => AcoesComuns.DevolverLivroEmprestado,
                _ when int.TryParse(userInput, out optionNumber) => AcoesComuns.Selecionar,
                _ => AcoesComuns.Repetir
            };

            if (action == AcoesComuns.Repetir)
            {
                Console.WriteLine("Entrada inválida. Tente novamente.");
            }
        } while (action == AcoesComuns.Repetir);
        return action;
    }

    static void EscreverOpcoesEntrada(AcoesComuns options)
    {
        Console.WriteLine("Opções de entrada:");
        if (options.HasFlag(AcoesComuns.DevolverLivroEmprestado))
        {
            Console.WriteLine(" - \"r\" para marcar como devolvido");
        }
        if (options.HasFlag(AcoesComuns.ProrrogarLivroEmprestado))
        {
            Console.WriteLine(" - \"e\" para prorrogar o empréstimo do livro");
        }
        if (options.HasFlag(AcoesComuns.RenovarAssociacaoLeitor))
        {
            Console.WriteLine(" - \"m\" para renovar a associação do leitor");
        }
        if (options.HasFlag(AcoesComuns.BuscarLeitores))
        {
            Console.WriteLine(" - \"s\" para nova busca");
        }
        if (options.HasFlag(AcoesComuns.BuscarLivros))
        {
            Console.WriteLine(" - \"b\" para consultar disponibilidade de livro");
        }
        if (options.HasFlag(AcoesComuns.Sair))
        {
            Console.WriteLine(" - \"q\" para sair");
        }
        if (options.HasFlag(AcoesComuns.Selecionar))
        {
            Console.WriteLine("Ou digite um número para selecionar um item da lista.");
        }
    }

    async Task<EstadoConsole> DetalhesLeitor()
    {
        Console.WriteLine($"Nome: {selectedPatronDetails.Nome}");
        Console.WriteLine($"Validade da associação: {selectedPatronDetails.FimAssociacao}");
        Console.WriteLine();
        Console.WriteLine("Empréstimos de livros:");
        int loanNumber = 1;
        foreach (Loan loan in selectedPatronDetails.Emprestimos)
        {
            Console.WriteLine($"{loanNumber}) {loan.ItemLivro!.Livro!.Titulo} - Devolução prevista: {loan.DataPrevistaDevolucao} - Devolvido: {(loan.DataDevolucao != null).ToString()}");
            loanNumber++;
        }

        AcoesComuns options = AcoesComuns.BuscarLeitores | AcoesComuns.Sair | AcoesComuns.Selecionar | AcoesComuns.RenovarAssociacaoLeitor | AcoesComuns.BuscarLivros;
        AcoesComuns action = LerOpcoesEntrada(options, out int selectedLoanNumber);
        if (action == AcoesComuns.Selecionar)
        {
            if (selectedLoanNumber >= 1 && selectedLoanNumber <= selectedPatronDetails.Emprestimos.Count())
            {
                var selectedLoan = selectedPatronDetails.Emprestimos.ElementAt(selectedLoanNumber - 1);
                selectedLoanDetails = selectedPatronDetails.Emprestimos.Where(l => l.Id == selectedLoan.Id).Single();
                return EstadoConsole.DetalhesEmprestimo;
            }
            else
            {
                Console.WriteLine("Número do empréstimo de livro inválido. Tente novamente.");
                return EstadoConsole.DetalhesLeitor;
            }
        }
        else if (action == AcoesComuns.Sair)
        {
            return EstadoConsole.Sair;
        }
        else if (action == AcoesComuns.BuscarLeitores)
        {
            return EstadoConsole.BuscaLeitor;
        }
        else if (action == AcoesComuns.RenovarAssociacaoLeitor)
        {
            var status = await _patronService.RenovarAssociacao(selectedPatronDetails.Id);
            Console.WriteLine(EnumHelper.ObterDescricao(status));
            // recarrega os dados após renovar a associação
            selectedPatronDetails = (await _patronRepository.ObterLeitor(selectedPatronDetails.Id))!;
            return EstadoConsole.DetalhesLeitor;
        }
        else if (action == AcoesComuns.BuscarLivros)
        {
            return await BuscarLivros(EstadoConsole.DetalhesLeitor);
        }

        throw new InvalidOperationException("An input option is not handled.");
    }

    async Task<EstadoConsole> DetalhesEmprestimo()
    {
        Console.WriteLine($"Título do livro: {selectedLoanDetails.ItemLivro!.Livro!.Titulo}");
        Console.WriteLine($"Autor do livro: {selectedLoanDetails.ItemLivro!.Livro!.Autor!.Nome}");
        Console.WriteLine($"Data prevista de devolução: {selectedLoanDetails.DataPrevistaDevolucao}");
        Console.WriteLine($"Devolvido: {(selectedLoanDetails.DataDevolucao != null).ToString()}");
        Console.WriteLine();

        AcoesComuns options = AcoesComuns.BuscarLeitores | AcoesComuns.Sair | AcoesComuns.DevolverLivroEmprestado | AcoesComuns.ProrrogarLivroEmprestado;
        AcoesComuns action = LerOpcoesEntrada(options, out int selectedLoanNumber);

        if (action == AcoesComuns.ProrrogarLivroEmprestado)
        {
            var status = await _loanService.ProrrogarEmprestimo(selectedLoanDetails.Id);
            Console.WriteLine(EnumHelper.ObterDescricao(status));

            // recarrega o empréstimo após prorrogar
            selectedPatronDetails = (await _patronRepository.ObterLeitor(selectedPatronDetails.Id))!;
            selectedLoanDetails = (await _loanRepository.ObterEmprestimo(selectedLoanDetails.Id))!;
            return EstadoConsole.DetalhesEmprestimo;
        }
        else if (action == AcoesComuns.DevolverLivroEmprestado)
        {
            var status = await _loanService.DevolverEmprestimo(selectedLoanDetails.Id);

            Console.WriteLine(EnumHelper.ObterDescricao(status));
            _currentState = EstadoConsole.DetalhesEmprestimo;
            // recarrega o empréstimo após devolução
            selectedLoanDetails = await _loanRepository.ObterEmprestimo(selectedLoanDetails.Id);
            return EstadoConsole.DetalhesEmprestimo;
        }
        else if (action == AcoesComuns.Sair)
        {
            return EstadoConsole.Sair;
        }
        else if (action == AcoesComuns.BuscarLeitores)
        {
            return EstadoConsole.BuscaLeitor;
        }

        throw new InvalidOperationException("An input option is not handled.");
    }

    async Task<EstadoConsole> BuscarLivros(EstadoConsole estadoRetorno)
    {
        string? inputTitle = null;
        while (string.IsNullOrWhiteSpace(inputTitle))
        {
            Console.Write("Digite um título de livro para buscar: ");
            inputTitle = Console.ReadLine();
        }

        await _jsonData.GarantirDadosCarregados();

        var book = _jsonData.Livros?.FirstOrDefault(b =>
            string.Equals(b.Titulo, inputTitle, StringComparison.OrdinalIgnoreCase));

        if (book == null)
        {
            Console.WriteLine("Livro não encontrado.");
            return estadoRetorno;
        }

        var bookItem = _jsonData.ItensLivro?.FirstOrDefault(bi => bi.LivroId == book.Id);

        if (bookItem == null)
        {
            Console.WriteLine($"{book.Titulo} está disponível para empréstimo");
            return estadoRetorno;
        }

        var activeLoan = _jsonData.Emprestimos?.FirstOrDefault(loan =>
            loan.ItemLivroId == bookItem.Id && loan.DataDevolucao == null);

        if (activeLoan == null)
        {
            Console.WriteLine($"{book.Titulo} está disponível para empréstimo");
        }
        else
        {
            Console.WriteLine($"{book.Titulo} está emprestado para outro leitor. A data prevista de devolução é {activeLoan.DataPrevistaDevolucao}");
        }

        return estadoRetorno;
    }
}



