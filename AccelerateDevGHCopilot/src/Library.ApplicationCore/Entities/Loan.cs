namespace Library.ApplicationCore.Entities;

public class Loan
{
    public int Id { get; set; }
    public int ItemLivroId { get; set; }
    public int LeitorId { get; set; }
    public Leitor? Leitor { get; set; }
    public DateTime DataEmprestimo { get; set; }
    public DateTime DataPrevistaDevolucao { get; set; }
    public DateTime? DataDevolucao { get; set; }
    public ItemLivro? ItemLivro { get; set; }
}



