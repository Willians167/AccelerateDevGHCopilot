namespace Library.ApplicationCore.Entities;

public class Leitor
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public DateTime FimAssociacao { get; set; }
    public DateTime InicioAssociacao { get; set; }
    public string? NomeImagem { get; set; }
    public ICollection<Loan> Emprestimos { get; set; } = new HashSet<Loan>();
}



