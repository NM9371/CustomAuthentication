using CustomAuthentication.Domain.Entities;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

public class MongoDbSettings
{
    public required string ConnectionString { get; set; }
    public required string DatabaseName { get; set; }
}

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    public IMongoCollection<User> Users => _database.GetCollection<User>("Users");

    public MongoDbContext(IOptions<MongoDbSettings> settings, IMongoClient client)
    {
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }
}
