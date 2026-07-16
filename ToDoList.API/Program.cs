using ToDoList.Infrastructure;
using Microsoft.EntityFrameworkCore;
using ToDoList.Domain.Repositories;
using ToDoList.Infrastructure.Repositories;
using ToDoList.Application.Interfaces;
using ToDoList.Application.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("ToDoListCs"); // ToDoListCs está declarado no appsettings.json
builder.Services.AddDbContext<ToDoListDbContext>(options =>
{
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString));
});

// Repositório (Infrastructure)
builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();

// Service (Application)
builder.Services.AddScoped<ITarefaService, TarefaService>();


builder.Services.AddControllers();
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
