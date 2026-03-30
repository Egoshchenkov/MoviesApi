using Microsoft.EntityFrameworkCore;

namespace MoviesApi.Data
{
    public class MovieContext: DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {

        }
        public DbSet<Movie> Movies { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData(

                new Movie { Id = 1, Title = "The Shawshank Redemption", Director = "Frank Darabont", Genre = "Drama", ReleaseYear = 1994 }

                );
        }

    }
}
