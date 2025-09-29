using CustomAuthentication.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

public class MongoDbSettings
{
    public string ConnectionString { get; set; }
    public string DatabaseName { get; set; }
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
