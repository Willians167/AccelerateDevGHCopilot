namespace Library.Console;

[Flags]
public enum AcoesComuns
{
    Repetir = 0,
    Selecionar = 1,
    Sair = 2,
    BuscarLeitores = 4,
    BuscarLivros = 8,
    RenovarAssociacaoLeitor = 16,
    DevolverLivroEmprestado = 32,
    ProrrogarLivroEmprestado = 64
}



