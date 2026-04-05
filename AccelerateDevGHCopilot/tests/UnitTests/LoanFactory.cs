using Library.ApplicationCore.Entities;

public static class LoanFactory
{
    public static int loanId = 777;

    public static Loan CreateReturnedLoanForPatron(Leitor patron)
    {
        return new Loan
        {
            Id = loanId++,
            DataPrevistaDevolucao = DateTime.Now.AddDays(1),
            DataDevolucao = DateTime.Now.AddDays(-1),
            LeitorId = patron.Id,
            Leitor = patron
        };
    }

    public static Loan CreateCurrentLoanForPatron(Leitor patron)
    {
        return new Loan
        {
            Id = loanId++,
            DataPrevistaDevolucao = DateTime.Now.AddDays(1),
            DataDevolucao = null,
            LeitorId = patron.Id,
            Leitor = patron
        };
    }

    public static Loan CreateExpiredLoanForPatron(Leitor patron)
    {
        return new Loan
        {
            Id = loanId++,
            DataPrevistaDevolucao = DateTime.Now.AddDays(-1),
            DataDevolucao = null,
            LeitorId = patron.Id,
            Leitor = patron
        };
    }
}


