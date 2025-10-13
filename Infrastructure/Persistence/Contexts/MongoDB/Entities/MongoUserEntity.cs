using CustomAuthentication.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Reflection;

namespace CustomAuthentication.Infrastructure.Persistence.Context.MongoDB.Entities;

public class MongoUserEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("login")]
    public string Login { get; set; } = null!;

    [BsonElement("passwordHash")]
    public byte[] PasswordHash { get; set; } = null!;

    [BsonElement("hashSalt")]
    public byte[] HashSalt { get; set; } = null!;

    public static MongoUserEntity FromDomain(User user)
    {
        return new MongoUserEntity
        {
            Id = user.Id,
            Login = user.Login,
            PasswordHash = user.PasswordHash,
            HashSalt = user.HashSalt
        };
    }

    public User ToDomain()
    {
        return (User)Activator.CreateInstance(
            typeof(User),
            BindingFlags.Instance | BindingFlags.NonPublic,
            binder: null,
            args: new object[] { Id, Login, PasswordHash, HashSalt },
            culture: null
        )!;
    }
}
