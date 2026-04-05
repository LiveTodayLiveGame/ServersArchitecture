using AuthServer._Server.Core.Models;
using Cysharp.Threading.Tasks;

namespace AuthServer._Server.Core.Services;

public class AuthService(IUserRepository userRepository, TokenService tokenService) :IAuthService
{
    public async UniTask<string?> LoginAsync(string email, string password)
    {
        var user = await userRepository.GetByEmailAsync(email);

        if (user == null) return null;
        if (user.IsBanned) return null;

        var validPassword = PasswordHasher.Verify(password, user.PasswordHash, user.Salt);

        if (!validPassword) return null;
        var token = tokenService.GenerateToken(user);

        return token;
    }

    public async UniTask<bool> RegisterAsync(string email, string password)
    {
        var existingUser = await userRepository.GetByEmailAsync(email);

        if (existingUser != null) return false;

        var (hash, salt) = PasswordHasher.Hash(password);

        var user = new User
        {
            Email = email,
            PasswordHash = hash,
            Salt = salt
        };

        await userRepository.CreateAsync(user);

        return true;
    }
}