namespace Library.ApplicationCore.Entities;

public class Livro
{
    public int Id { get; set; }
    public required string Titulo { get; set; }
    public int AutorId { get; set; }
    public required string Genero { get; set; }
    public required string NomeImagem { get; set; }
    public required string ISBN { get; set; }
    public Autor? Autor { get; set; }
}



