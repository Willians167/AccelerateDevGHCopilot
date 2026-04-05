using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.ApplicationCore.Enums;

public class LoanService : ILoanService
{
    private ILoanRepository _loanRepository;

    public LoanService(ILoanRepository loanRepository)
    {
        _loanRepository = loanRepository;
    }

    public async Task<LoanReturnStatus> DevolverEmprestimo(int loanId)
    {
        Loan? loan = await _loanRepository.ObterEmprestimo(loanId);
        if (loan == null)
        {
            return LoanReturnStatus.EmprestimoNaoEncontrado;
        }

        // check if already returned
        if (loan.DataDevolucao != null)
        {
            return LoanReturnStatus.JaDevolvido;
        }

        loan.DataDevolucao = DateTime.Now;
        try
        {
            await _loanRepository.AtualizarEmprestimo(loan);
            return LoanReturnStatus.Sucesso;
        }
        catch (Exception e)
        {
            return LoanReturnStatus.Erro;
        }
    }

    public const int DiasProrrogacao = 14;

    public async Task<LoanExtensionStatus> ProrrogarEmprestimo(int loanId)
    {
        var loan = await _loanRepository.ObterEmprestimo(loanId);

        if (loan == null)
            return LoanExtensionStatus.EmprestimoNaoEncontrado;

        // Check if patron's membership is expired
        if (loan.Leitor!.FimAssociacao < DateTime.Now)
            return LoanExtensionStatus.AssociacaoExpirada;

        if (loan.DataDevolucao != null)
            return LoanExtensionStatus.EmprestimoDevolvido;

        if (loan.DataPrevistaDevolucao < DateTime.Now)
            return LoanExtensionStatus.EmprestimoExpirado;

        loan.DataPrevistaDevolucao = loan.DataPrevistaDevolucao.AddDays(DiasProrrogacao);
        try
        {
            await _loanRepository.AtualizarEmprestimo(loan);
            return LoanExtensionStatus.Sucesso;
        }
        catch (Exception e)
        {
            return LoanExtensionStatus.Erro;
        }
    }
}


