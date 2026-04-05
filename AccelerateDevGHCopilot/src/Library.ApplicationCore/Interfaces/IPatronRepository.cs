using Library.ApplicationCore.Entities;

namespace Library.ApplicationCore;

public interface IPatronRepository {
    Task<Leitor?> ObterLeitor(int patronId);
    Task<List<Leitor>> BuscarLeitores(string searchInput);
    Task AtualizarLeitor(Leitor patron);
}




