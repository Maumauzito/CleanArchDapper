using AutoMapper;
using CleanArchDapper.Application.Interfaces;
using CleanArchDapper.Application.Mappers;
using CleanArchDapper.Application.Services;
using CleanArchDapper.Domain.Interfaces;
using CleanArchDapper.Infrastructure;
using CleanArchDapper.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração da infraestrutura
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddSingleton(m => new MapperConfiguration(cfg =>
{
    cfg.AddProfile<MapperProfile>();
}).CreateMapper());

// Injeção de dependência
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProductService, ProductService>();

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
