
using Microsoft.EntityFrameworkCore;
using MoviesApi.Data;
using MoviesApi.Controllers;

namespace MoviesApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<MovieContext>(options => options.UseSqlite("Data Source=movies.db"));
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            using (var scope = app.Services.CreateScope())
            {
                var db=scope.ServiceProvider.GetRequiredService<MovieContext>();
                db.Database.EnsureCreated();
            }

            app.UseAuthorization();
            

            app.MapControllers();

                      //  app.MapMovieEndpoints();

            app.Run();
        }
    }
}
