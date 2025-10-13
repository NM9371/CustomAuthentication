using CustomAuthentication.Application.Interfaces;
using JWT;
using JWT.Algorithms;
using JWT.Builder;
using JWT.Exceptions;
using JWT.Serializers;
using System.Security.Cryptography;
using System.Text.Json;

namespace CustomAuthentication.Infrastructure.Services
{
    public class JWTHandler : ITokenHandler
    {
        private readonly IKey _key;

        public JWTHandler(IKey key)
        {
            _key = key;
        }

        public string GenerateToken(string? userID, string login)
        {
            RSA RSA256Key = _key.GetOrAdd();
            string token = JwtBuilder.Create()
                      .WithAlgorithm(new RS256Algorithm(RSA256Key, RSA256Key))
                      .AddClaim("exp", DateTimeOffset.UtcNow.AddMinutes(1).ToUnixTimeSeconds())
                      .AddClaim("login", login)
                      .AddClaim("userId", userID)
                      .Encode();
            return token;
        }

        public string? VerifyToken(string token)
        {
            try
            {
                RSA RSA256Key = _key.GetOrAdd();
                IJsonSerializer serializer = new JsonNetSerializer();
                IDateTimeProvider provider = new UtcDateTimeProvider();
                IJwtValidator validator = new JwtValidator(serializer, provider);
                IBase64UrlEncoder urlEncoder = new JwtBase64UrlEncoder();
                IJwtAlgorithm algorithm = new RS256Algorithm(RSA256Key, RSA256Key);
                IJwtDecoder decoder = new JwtDecoder(serializer, validator, urlEncoder, algorithm);

                if (token.StartsWith("Bearer "))
                {
                    token = token.Substring("Bearer ".Length).Trim();
                }
                var json = decoder.Decode(token);
                var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                var userId = root.GetProperty("userId").GetString();

                return userId;

            }
            catch (TokenNotYetValidException)
            {
                throw new UnauthorizedAccessException("Token is not valid yet");
            }
            catch (TokenExpiredException)
            {
                throw new UnauthorizedAccessException("Token has expired");
            }
            catch (SignatureVerificationException)
            {
                throw new UnauthorizedAccessException("Token has invalid signature");
            }
            catch (Exception ex)
            {
                throw new UnauthorizedAccessException(ex.Message);
            }

        }

    }
}