using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace CustomAuthentication.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] HashSalt { get; set; }

    }

    public class UserDTO
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public class UserPasswordUpdateModel
    {
        public string OldLogin { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

    }

}