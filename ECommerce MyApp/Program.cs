using ECommerce_MyApp.Application.Helpers;
using ECommerce_MyApp.Application.Services;
using ECommerce_MyApp.Infrastructure;
using ECommerce_MyApp.Infrastructure.Database;
using Microsoft.EntityFrameworkCore; 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseOracle(
        builder.Configuration.GetConnectionString("ConnStr"),
        oracleOptions =>
        {
            oracleOptions.CommandTimeout(120); // seconds
        });
});


builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<EncryptionHelper>();


var configuration = builder.Configuration;
builder.Services.AddSingleton<IConfiguration>(configuration);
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

app.Run();

