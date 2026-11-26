using WebFilmes.Models;
using WebFilmes.ViewModels;

namespace WebFilmes.Repositories
{
    public interface IFilmesRepositories
    {
        Task<IReadOnlyList<Filme>> ListarAsync (string? termoBusca, CancellationToken cancellationToken = default);
        Task<Filme?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default);
    
        Task<Filme?> ObterPorIdParaLeituraAsync(int id,CancellationToken cancellationToken = default);
        Task<bool> ExisteAlgumAsync(int id, CancellationToken cancellationToken = default);
        Task AdicionarAsync(Filme filmes, CancellationToken cancellationToken = default);
        void Remover(Filme filmes);
        Task SalvarAsync(CancellationToken cancelToken= default);
        
    }
}



