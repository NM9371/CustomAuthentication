namespace CustomAuthentication.Domain.Entities
{
    public class User
    {

        public string Id { get; set; }
        public string Login { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] HashSalt { get; set; }

        private User(string login, byte[] hash, byte[] salt)
        {
            Id = Guid.NewGuid().ToString();
            Login = login;
            PasswordHash = hash;
            HashSalt = salt;
        }

        internal User(string id, string login, byte[] hash, byte[] salt)
        {
            Id = id;
            Login = login;
            PasswordHash = hash;
            HashSalt = salt;
        }

        public static User Create(string login, byte[] hash, byte[] salt)
            => new(login, hash, salt);

        public static User Rehydrate(string id, string login, byte[] hash, byte[] salt)
            => new(id, login, hash, salt);
    }
}