using MoviesApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.Http.HttpResults;
namespace MoviesApi
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Director { get; set; }
        public int ReleaseYear { get; set; }
        public string Genre { get; set; }
    }


public static class MovieEndpoints
{
	public static void MapMovieEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Movie").WithTags(nameof(Movie));

        group.MapGet("/", async (MovieContext db) =>
        {
            return await db.Movies.ToListAsync();
        })
        .WithName("GetAllMovies");

        group.MapGet("/{id}", async Task<Results<Ok<Movie>, NotFound>> (int id, MovieContext db) =>
        {
            return await db.Movies.AsNoTracking()
                .FirstOrDefaultAsync(model => model.Id == id)
                is Movie model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetMovieById");

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, Movie movie, MovieContext db) =>
        {
            var affected = await db.Movies
                .Where(model => model.Id == id)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.Id, movie.Id)
                  .SetProperty(m => m.Title, movie.Title)
                  .SetProperty(m => m.Director, movie.Director)
                  .SetProperty(m => m.ReleaseYear, movie.ReleaseYear)
                  .SetProperty(m => m.Genre, movie.Genre)
                  );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateMovie");

        group.MapPost("/", async (Movie movie, MovieContext db) =>
        {
            db.Movies.Add(movie);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Movie/{movie.Id}",movie);
        })
        .WithName("CreateMovie");

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, MovieContext db) =>
        {
            var affected = await db.Movies
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteMovie");
    }
}}
