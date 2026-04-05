using Cysharp.Threading.Tasks;

namespace AuthServer._Server.Core.Models;

public class UserRepository: IUserRepository
{
    private readonly List<User> _users = new();

    public UniTask<User?> GetByEmailAsync(string email)
    {
        var user = _users.FirstOrDefault(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        return UniTask.FromResult(user);
    }

    public UniTask<User?> GetByIdAsync(Guid id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        return UniTask.FromResult(user);
    }

    public UniTask CreateAsync(User user)
    {
        _users.Add(user);
        return UniTask.CompletedTask;
    }
}