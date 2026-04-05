namespace Library.ApplicationCore.Entities;

public class ItemLivro
{
    public int Id { get; set; }
    public int LivroId { get; set; }
    public DateTime DataAquisicao { get; set; }
    public string? Condicao { get; set; }
    public Livro? Livro { get; set; }
}



