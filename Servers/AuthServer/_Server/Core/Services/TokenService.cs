using System.Security.Cryptography;
using AuthServer._Server.Core.Models;

namespace AuthServer._Server.Core.Services;

public class TokenService: ITokenService
{
    private readonly Dictionary<string, Guid> _sessions = new();

    public string GenerateToken(User user)
    {
        var tokenBytes = RandomNumberGenerator.GetBytes(32);
        var token = Convert.ToBase64String(tokenBytes);

        _sessions[token] = user.Id;

        return token;
    }

    public Guid? ValidateToken(string token)
    {
        if (_sessions.TryGetValue(token, out var userId))
            return userId;

        return null;
    }
}