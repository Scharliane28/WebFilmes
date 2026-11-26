using Microsoft.EntityFrameworkCore;
using WebFilmes.Models;

namespace WebFilmes.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options ): DbContext(options)
    {
        public DbSet<Filme> Filmes=> Set <Filme>();

    }
}
