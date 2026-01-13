using System.Collections.Concurrent;
using Task1Backend.Models;
using Task1Backend.Repositories;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<string, User> _usersByEmail = new();

    private static string NormalizeEmail(string email)
        => email.Trim().ToLowerInvariant();

    public Task<User> CreateAsync(string firstName, string lastName, string email, CancellationToken ct = default)
    {
        var emailN = NormalizeEmail(email);

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = emailN
        };

        if (!_usersByEmail.TryAdd(emailN, user))
            throw new InvalidOperationException("USER_ALREADY_EXISTS");

        return Task.FromResult(user);
    }

    public Task<User?> FindByEmailAsync(string email, CancellationToken ct = default)
    {
        var emailN = NormalizeEmail(email);
        _usersByEmail.TryGetValue(emailN, out var user);
        return Task.FromResult(user);
    }
}
