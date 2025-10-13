using System.Security.Cryptography;

namespace CustomAuthentication.Application.Interfaces
{
    public interface IKey
    {
        RSA GetOrAdd();

    }
}