using Microsoft.EntityFrameworkCore;

namespace WebFilmes.Data
{
    public class WebFilmesContext : DbContext
    {
        public WebFilmesContext (DbContextOptions<WebFilmesContext> options)
            : base(options)
        {
        }

        public DbSet<WebFilmes.Model.Filme> Filme { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WebFilmes.Model.Filme>(
                entity => entity.Property(e => e.Preco).HasDefaultValue(0));

            modelBuilder.Entity<WebFilmes.Model.Filme>(
                entity => entity
                    .ToTable(b => b.HasCheckConstraint("ck_avaliacao", "avaliacao >= 0 and avaliacao <= 10"))
                    .Property(e => e.Avaliacao).HasDefaultValue(0));

            base.OnModelCreating(modelBuilder);
        }
    }
}
