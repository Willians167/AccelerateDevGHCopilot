using Library.ApplicationCore;
using Library.ApplicationCore.Entities;

namespace Library.Infrastructure.Data;

public class JsonPatronRepository : IPatronRepository
{
    private readonly JsonData _jsonData;

    public JsonPatronRepository(JsonData jsonData)
    {
        _jsonData = jsonData;
    }

    public async Task<List<Leitor>> BuscarLeitores(string searchInput)
    {
        await _jsonData.GarantirDadosCarregados();

        List<Leitor> searchResults = new List<Leitor>();
        foreach (Leitor patron in _jsonData.Leitores)
        {
            if (patron.Nome.Contains(searchInput))
            {
                searchResults.Add(patron);
            }
        }
        searchResults.Sort((p1, p2) => String.Compare(p1.Nome, p2.Nome));

        searchResults = _jsonData.ObterLeitoresPopulados(searchResults);

        return searchResults;
    }

    public async Task<Leitor?> ObterLeitor(int id)
    {
        await _jsonData.GarantirDadosCarregados();

        foreach (Leitor patron in _jsonData.Leitores!)
        {
            if (patron.Id == id)
            {
                Leitor populated = _jsonData.ObterLeitorPopulado(patron);
                return populated;
            }
        }
        return null;
    }

    public async Task AtualizarLeitor(Leitor patron)
    {
        await _jsonData.GarantirDadosCarregados();
        var patrons = _jsonData.Leitores!;
        Leitor existingPatron = null;
        foreach (var p in patrons)
        {
            if (p.Id == patron.Id)
            {
                existingPatron = p;
                break;
            }
        }
        if (existingPatron != null)
        {
            existingPatron.Nome = patron.Nome;
            existingPatron.NomeImagem = patron.NomeImagem;
            existingPatron.InicioAssociacao = patron.InicioAssociacao;
            existingPatron.FimAssociacao = patron.FimAssociacao;
            existingPatron.Emprestimos = patron.Emprestimos;
            await _jsonData.SalvarLeitores(patrons);
            await _jsonData.CarregarDados();
        }
    }
}



