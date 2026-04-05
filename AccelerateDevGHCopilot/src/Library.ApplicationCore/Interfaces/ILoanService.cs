using Library.ApplicationCore.Enums;

public interface ILoanService
{
    Task<LoanReturnStatus> DevolverEmprestimo(int loanId);
    Task<LoanExtensionStatus> ProrrogarEmprestimo(int loanId);
}


