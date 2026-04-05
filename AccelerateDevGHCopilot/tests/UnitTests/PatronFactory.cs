using Library.ApplicationCore.Entities;

public static class PatronFactory
{
    public static int patronId = 42;
    
    public static Leitor CreateCurrentPatron()
    {
        return new Leitor
        {
            Id = patronId++,
            Nome = "John Doe",
            FimAssociacao = DateTime.Now.AddDays(1),
            Emprestimos = new List<Loan>()
        };
    }

        public static Leitor CreateTooEarlyToRenewPatron()
    {
        return new Leitor
        {
            Id = patronId++,
            Nome = "John Doe",
            FimAssociacao = DateTime.Now.AddMonths(2),
            Emprestimos = new List<Loan>()
        };
    }
    
    public static Leitor CreateExpiredPatron()
    {
        return new Leitor
        {
            Id = patronId++,
            Nome = "John Doe",
            FimAssociacao = DateTime.Now.AddMonths(-2),
            Emprestimos = new List<Loan>()
        };
    }
}


