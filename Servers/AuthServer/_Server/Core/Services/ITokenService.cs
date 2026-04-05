using AuthServer._Server.Core.Models;

namespace AuthServer._Server.Core.Services;

public interface ITokenService
{
    public string GenerateToken(User user);

    public Guid? ValidateToken(string token);
}