using Microsoft.EntityFrameworkCore;
using Parcial2.Data;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("UmgDatabase");
builder.Services.AddDbContext<TriajeDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseDeveloperExceptionPage();

// Es importante que MapOpenApi vaya antes o junto con Scalar para que cargue la documentación
app.MapOpenApi();
app.MapScalarApiReference();

app.UseAuthorization();
app.MapControllers();

app.Run();