using GithubAPI.Data;
using GithubAPI.DbRepositories;
using GithubAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("GithubDbConnectionString"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("GithubDbConnectionString"))));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IGithubRepoRepository,GithubRepoRepository>();
builder.Services.AddHttpClient<IGithubService, GithubService>(
    client =>
    {
        client.BaseAddress =
            new Uri("https://api.github.com/");

        client.Timeout =
            TimeSpan.FromSeconds(30);
    });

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
app.Run();
