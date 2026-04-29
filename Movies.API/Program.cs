//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.

//builder.Services.AddControllers();
//builder.Services.AddApiVersioning();

//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();

using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Movies.Application.Handlers;
using Movies.Application.Queries;
using Movies.Core.Repositories;
using Movies.Core.Repositories.Base;
using Movies.Infrastructure.Data;
using Movies.Infrastructure.Repositories;
using Movies.Infrastructure.Repositories.Base;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// Add services to the container
// =====================================

builder.Services.AddControllers();

builder.Services.AddApiVersioning();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Movie Review API",
        Version = "v1"
    });
});

// =====================================
// Database Context
// =====================================

builder.Services.AddDbContext<MovieContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MoviesConnection")
    ));

// =====================================
// MediatR
// =====================================

//builder.Services.AddMediatR(
//    typeof(CreateMovieCommandHandler).GetTypeInfo().Assembly
//);

//builder.Services.AddMediatR(cfg =>
//{
//    cfg.RegisterServicesFromAssembly(typeof(CreateMovieCommandHandler).Assembly);
//});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateMovieCommandHandler).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(GetMoviesByDirectorNameQuery).Assembly);
});


// =====================================
// Repositories
// =====================================

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddTransient<IMovieRepository, MovieRepository>();

var app = builder.Build();

// =====================================
// Seed Database
// =====================================

await CreateAndSeedDb(app);

// =====================================
// Configure HTTP request pipeline
// =====================================

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Movie Review API V1");
    });
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Run();


// =====================================
// Database Seed Method
// =====================================

static async Task CreateAndSeedDb(WebApplication app)
{
    using var scope = app.Services.CreateScope();

    var services = scope.ServiceProvider;
    var loggerFactory = services.GetRequiredService<ILoggerFactory>();

    try
    {
        var moviesContext = services.GetRequiredService<MovieContext>();

        await MovieContextSeed.SeedAsync(moviesContext, loggerFactory);
    }
    catch (Exception ex)
    {
        var logger = loggerFactory.CreateLogger<Program>();

        logger.LogError(ex, "Exception occurred in API");
    }
}