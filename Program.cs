using CustomAuthentication.Repositories;
using CustomAuthentication.Services;
using CustomAuthentication.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddTransient<IHasher, SHA256Hasher>();
builder.Services.AddTransient<ITokenHandler, JWTHandler>();
builder.Services.AddSingleton<IKey, RSA256Key>();
builder.Services.AddTransient<IUserRepository, PostgresUserRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
