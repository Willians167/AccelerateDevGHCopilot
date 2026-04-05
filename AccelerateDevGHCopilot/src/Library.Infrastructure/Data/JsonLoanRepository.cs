using Library.ApplicationCore;
using Library.ApplicationCore.Entities;

namespace Library.Infrastructure.Data;

public class JsonLoanRepository : ILoanRepository
{
    private readonly JsonData _jsonData;

    public JsonLoanRepository(JsonData jsonData)
    {
        _jsonData = jsonData;
    }

    public async Task<Loan?> ObterEmprestimo(int id)
    {
        await _jsonData.GarantirDadosCarregados();

        foreach (Loan loan in _jsonData.Emprestimos!)
        {
            if (loan.Id == id)
            {
                Loan populated = _jsonData.ObterEmprestimoPopulado(loan);
                return populated;
            }
        }
        return null;
    }

    public async Task AtualizarEmprestimo(Loan loan)
    {
        Loan? existingLoan = null;
        foreach (Loan l in _jsonData.Emprestimos!)
        {
            if (l.Id == loan.Id)
            {
                existingLoan = l;
                break;
            }
        }

        if (existingLoan != null)
        {
            existingLoan.ItemLivroId = loan.ItemLivroId;
            existingLoan.LeitorId = loan.LeitorId;
            existingLoan.DataEmprestimo = loan.DataEmprestimo;
            existingLoan.DataPrevistaDevolucao = loan.DataPrevistaDevolucao;
            existingLoan.DataDevolucao = loan.DataDevolucao;

            await _jsonData.SalvarEmprestimos(_jsonData.Emprestimos!);

            await _jsonData.CarregarDados();
        }
    }
}


