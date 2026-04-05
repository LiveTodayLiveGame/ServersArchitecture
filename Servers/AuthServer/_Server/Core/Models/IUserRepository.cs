using Cysharp.Threading.Tasks;

namespace AuthServer._Server.Core.Models;

public interface IUserRepository
{
    UniTask<User?> GetByEmailAsync(string email);

    UniTask<User?> GetByIdAsync(Guid id);

    UniTask CreateAsync(User user);
}