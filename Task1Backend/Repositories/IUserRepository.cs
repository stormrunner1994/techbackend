using Task1Backend.Models;

namespace Task1Backend.Repositories
{
    public interface IUserRepository
    {
        Task<User> CreateAsync(string firstName, string lastName, string email, CancellationToken ct = default);
        Task<User?> FindByEmailAsync(string email, CancellationToken ct = default);
    }
}