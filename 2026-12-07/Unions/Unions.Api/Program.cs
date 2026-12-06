using Unions.Business.WithExceptions;
using Unions.Business.WithUnions;
using Unions.Data;

var builder = WebApplication.CreateBuilder(args);

// in-memory "databank" (singleton, zodat de data tussen requests blijft bestaan)
builder.Services.AddSingleton<UserRepository>();

// twee implemenaties van dezelfde logica
builder.Services.AddScoped<ExceptionUserService>();
builder.Services.AddScoped<UnionUserService>();

// twee controllers, een per stijl
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
