using Microsoft.EntityFrameworkCore;
using WebFilmes.Data;
using WebFilmes.Models;
using WebFilmes.ViewModels;

namespace WebFilmes.Repositories
{
    public class FilmeRepositories(AppDbContext context) : IFilmesRepositories
    {
     public async Task AdicionarAsync(Filme filme, CancellationToken cancellationToken = default) =>
        await context.Filmes.AddAsync(filme, cancellationToken);


         public async Task<bool> ExisteAlgumAsync(int id, CancellationToken cancellationToken = default)
        {
            return await context.Filmes.AnyAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Filme>> ListarAsync(string? termoBusca, CancellationToken cancellationToken = default)
        {
            var consulta = context.Filmes.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(termoBusca))
            {
                var termo = termoBusca.Trim();
                consulta = consulta.Where(filmes => filmes.Titulo.Contains(termo) || filmes.Genero.Contains(termo));
            }
            return await consulta.OrderBy(f => f.Titulo).ToListAsync(cancellationToken);
        }

     public async Task<Filme?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Filmes.FirstOrDefaultAsync(filme => filme.Id == id, cancellationToken);

     public async Task<Filme?> ObterPorIdParaLeituraAsync(int id, CancellationToken cancellationToken = default) =>
       await context.Filmes.AsNoTracking().FirstOrDefaultAsync(filme => filme.Id == id, cancellationToken);



        public void Remover(Filme filme) => context.Filmes.Remove(filme);


     public async Task SalvarAsync(CancellationToken cancellationToken = default) =>
        await context.SaveChangesAsync(cancellationToken);
    }
}


