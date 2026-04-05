using Cysharp.Threading.Tasks;

namespace AuthServer._Server.Core.Services;

public interface IAuthService
{
    public UniTask<string?> LoginAsync(string email, string password);

    public UniTask<bool> RegisterAsync(string email, string password);
}