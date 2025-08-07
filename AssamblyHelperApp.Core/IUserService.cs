namespace AssamblyHelperApp.Core;

public interface IUserService : IScopedService
{
    Task<User> GetUserByIdAsync(int userId);
    Task<User> CreateUserAsync(CreateUserRequest request);
}