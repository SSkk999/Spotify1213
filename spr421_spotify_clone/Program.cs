using Microsoft.EntityFrameworkCore;
using spr421_spotify_clone.DAL;
using spr421_spotify_clone.DAL.Entities;
using spr421_spotify_clone.DAL.Repositories;
using spr421_spotify_clone.DAL.Repositories.Artist;
using spr421_spotify_clone.DAL.Repositories.Genre;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Add dbcontext
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultDb"));
});

// Add repositories
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<IArtistRepository, ArtistRepository>();
builder.Services.AddScoped<ITrackRepository, TrackRepository>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    ArtistRepository s = new ArtistRepository(dbContext);
    TrackRepository s2 = new TrackRepository(dbContext);
    var a = s.GetTracks("Bohemian Rhapsody");
    foreach (var item in a)
    {
        Console.WriteLine(item.Name);
    }
    Console.WriteLine("-------------");
    var a2 = s.GetByName("Freddie Mercury");
    foreach (var item in a2)
    {
        Console.WriteLine(item.Name);
    }
    Console.WriteLine("-------------");
    var t1 = s2.GetByTitle("Bohemian Rhapsody");
    foreach (var item in t1)
    {
        Console.WriteLine(item.Title);
    }
    Console.WriteLine("-------------");
    var t2 = s2.GetByGenre("Rock");
    foreach (var item in t2)
    {
        Console.WriteLine(item.Title);
    }
    Console.WriteLine("-------------");
    Console.WriteLine("s");
    var t3 = s2.GetByArtist("Freddie Mercury");
    foreach (var item in t3)
    {
        Console.WriteLine(item.Title);
    }
    Console.WriteLine("s");

    var artist = new ArtistEntity
    {
        Id = "g16", 
        Name = "Linkin Park",
        Description = "American rock band formed in 1996",
        ImageUrl = "https://example.com/linkinpark.jpg"
    };
    s2.AddArtist(artist, "Bohemian Rhapsody");
}

app.Run();


