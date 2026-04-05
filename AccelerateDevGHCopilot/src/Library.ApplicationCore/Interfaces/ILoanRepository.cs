using Library.ApplicationCore.Entities;

namespace Library.ApplicationCore;

public interface ILoanRepository {
    Task<Loan?> ObterEmprestimo(int loanId);
    Task AtualizarEmprestimo(Loan loan);
}


