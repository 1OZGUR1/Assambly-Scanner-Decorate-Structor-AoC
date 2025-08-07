using AssamblyHelperApp.Core;
using Microsoft.Extensions.Logging;

namespace AssamblyHelperApp.Services;

public class UserService : IUserService, ICacheableService
{
    private readonly ILogger<UserService> _logger;
    private static readonly List<User> _users = new();
    private static int _userIdCounter = 1;

    public string CacheKey => "UserService";

    public UserService(ILogger<UserService> logger)
    {
        _logger = logger;
    }

    public async Task<User> GetUserByIdAsync(int userId)
    {
        _logger.LogInformation("Retrieving user {UserId}", userId);
        await Task.Delay(50);

        var user = _users.FirstOrDefault(x => x.Id == userId);
        if (user == null)
        {
            _logger.LogWarning("User {UserId} not found", userId);
        }

        return user!;
    }

    public async Task<User> CreateUserAsync(CreateUserRequest request)
    {
        _logger.LogInformation("Creating user with email {Email}", request.Email);

        var user = new User
        {
            Id = _userIdCounter++,
            Name = request.Name,
            Email = request.Email,
            CreatedAt = DateTime.UtcNow
        };

        _users.Add(user);
        _logger.LogInformation("User {UserId} created successfully", user.Id);

        return user;
    }
}