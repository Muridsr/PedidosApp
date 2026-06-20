using Microsoft.EntityFrameworkCore;
using PedidosApp.Api.Contexts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

//Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//MediatR
builder.Services.AddMediatR(m => {
    m.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
});

//Injeção de dependência
builder.Services.AddDbContext<SqlServerContext>
    (option => option.UseSqlServer
    (builder.Configuration.GetConnectionString("SqlServer")));

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
