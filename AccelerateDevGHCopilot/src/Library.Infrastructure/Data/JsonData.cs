using System.Text.Json;
using Library.ApplicationCore.Entities;
using Microsoft.Extensions.Configuration;

namespace Library.Infrastructure.Data;

public class JsonData
{
    public List<Autor>? Autores { get; set; }
    public List<Livro>? Livros { get; set; }
    public List<ItemLivro>? ItensLivro { get; set; }
    public List<Leitor>? Leitores { get; set; }
    public List<Loan>? Emprestimos { get; set; }

    private readonly string _authorsPath;
    private readonly string _booksPath;
    private readonly string _bookItemsPath;
    private readonly string _patronsPath;
    private readonly string _loansPath;

    public JsonData(IConfiguration configuration)
    {
        var section = configuration.GetSection("JsonPaths");
        _authorsPath = section["Autores"] ?? Path.Combine("Json", "Autores.json");
        _booksPath = section["Livros"] ?? Path.Combine("Json", "Livros.json");
        _bookItemsPath = section["ItensLivro"] ?? Path.Combine("Json", "ItensLivro.json");
        _patronsPath = section["Leitores"] ?? Path.Combine("Json", "Leitores.json");
        _loansPath = section["Emprestimos"] ?? Path.Combine("Json", "Emprestimos.json");
    }

    public async Task GarantirDadosCarregados()
    {
        if (Leitores == null)
        {
            await CarregarDados();
        }
    }

    public async Task CarregarDados()
    {
        Autores = await LoadJson<List<Autor>>(_authorsPath);
        Livros = await LoadJson<List<Livro>>(_booksPath);
        ItensLivro = await LoadJson<List<ItemLivro>>(_bookItemsPath);
        Leitores = await LoadJson<List<Leitor>>(_patronsPath);
        Emprestimos = await LoadJson<List<Loan>>(_loansPath);
    }

    public async Task SalvarEmprestimos(IEnumerable<Loan> loans)
    {
        List<Loan> loanList = new List<Loan>();
        foreach (var l in loans)
        {
            Loan loan = new Loan
            {
                // making sure only a subset of properties is set and saved
                Id = l.Id,
                ItemLivroId = l.ItemLivroId,
                LeitorId = l.LeitorId,
                DataEmprestimo = l.DataEmprestimo,
                DataPrevistaDevolucao = l.DataPrevistaDevolucao,
                DataDevolucao = l.DataDevolucao
            };
            loanList.Add(loan);
        }
        await SaveJson(_loansPath, loanList);
    }

    public async Task SalvarLeitores(IEnumerable<Leitor> patrons)
    {
        await SaveJson(_patronsPath, patrons.Select(p => new Leitor
        {
            Id = p.Id,
            Nome = p.Nome,
            InicioAssociacao = p.InicioAssociacao,
            FimAssociacao = p.FimAssociacao,
            NomeImagem = p.NomeImagem,
        }).ToList());
    }

    private async Task SaveJson<T>(string filePath, T data)
    {
        using (FileStream jsonStream = File.Create(filePath))
        {
            await JsonSerializer.SerializeAsync(jsonStream, data);
        }
    }

    public List<Leitor> ObterLeitoresPopulados(IEnumerable<Leitor> patrons)
    {
        List<Leitor> populated = new List<Leitor>();
        foreach (Leitor patron in patrons)
        {
            populated.Add(ObterLeitorPopulado(patron));
        }
        return populated;
    }

    public Leitor ObterLeitorPopulado(Leitor p)
    {
        Leitor populated = new Leitor
        {
            Id = p.Id,
            Nome = p.Nome,
            NomeImagem = p.NomeImagem,
            InicioAssociacao = p.InicioAssociacao,
            FimAssociacao = p.FimAssociacao,
            Emprestimos = new List<Loan>()
        };

        foreach (Loan loan in Emprestimos!)
        {
            if (loan.LeitorId == p.Id)
            {
                populated.Emprestimos.Add(ObterEmprestimoPopulado(loan));
            }
        }

        return populated;
    }

    public Loan ObterEmprestimoPopulado(Loan l)
    {
        Loan populated = new Loan
        {
            Id = l.Id,
            ItemLivroId = l.ItemLivroId,
            LeitorId = l.LeitorId,
            DataEmprestimo = l.DataEmprestimo,
            DataPrevistaDevolucao = l.DataPrevistaDevolucao,
            DataDevolucao = l.DataDevolucao
        };

        foreach (ItemLivro bi in ItensLivro!)
        {
            if (bi.Id == l.ItemLivroId)
            {
                populated.ItemLivro = ObterItemLivroPopulado(bi);
                break;
            }
        }

        foreach (Leitor p in Leitores!)
        {
            if (p.Id == l.LeitorId)
            {
                populated.Leitor = p;
                break;
            }
        }

        return populated;
    }

    public ItemLivro ObterItemLivroPopulado(ItemLivro bi)
    {
        ItemLivro populated = new ItemLivro
        {
            Id = bi.Id,
            LivroId = bi.LivroId,
            DataAquisicao = bi.DataAquisicao,
            Condicao = bi.Condicao
        };

        foreach (Livro b in Livros!)
        {
            if (b.Id == bi.LivroId)
            {
                populated.Livro = ObterLivroPopulado(b);
                break;
            }
        }

        return populated;
    }

    public Livro ObterLivroPopulado(Livro b)
    {
        Livro populated = new Livro
        {
            Id = b.Id,
            Titulo = b.Titulo,
            AutorId = b.AutorId,
            Genero = b.Genero,
            ISBN = b.ISBN,
            NomeImagem = b.NomeImagem
        };

        foreach (Autor a in Autores!)
        {
            if (a.Id == b.AutorId)
            {
                populated.Autor = new Autor
                {
                    Id = a.Id,
                    Nome = a.Nome
                };
                break;
            }
        }

        return populated;
    }

    private async Task<T?> LoadJson<T>(string filePath)
    {
        using (FileStream jsonStream = File.OpenRead(filePath))
        {
            return await JsonSerializer.DeserializeAsync<T>(jsonStream);
        }
    }

}



