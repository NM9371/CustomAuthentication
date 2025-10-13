using CustomAuthentication.Application.Interfaces;
using CustomAuthentication.Application.UseCases;
using CustomAuthentication.Infrastructure.Persistence.Contexts;
using CustomAuthentication.Infrastructure.Services;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddTransient<IHasher, SHA256Hasher>();
builder.Services.AddTransient<ITokenHandler, JWTHandler>();
builder.Services.AddSingleton<IKey, RSA256Key>();

builder.Services.AddScoped<AuthenticateUserHandler>();
builder.Services.AddScoped<UserHandler>();

builder.Services.AddTransient<IUserRepository, MongoUserRepository>();
builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoSettings"));
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.Configure<KafkaSettings>(builder.Configuration.GetSection("Kafka"));
builder.Services.AddSingleton<KafkaProducer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
