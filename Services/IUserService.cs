using MyApi.Dto;
using MyApi.Models;
using MyApi.Models.Requests;

namespace MyApi.Services;

public interface IUserService
{
    Task<User> CreateUserAsync(CreateUserRequest request);
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);

    Task<List<UserDto>?> GetUsersWithSpendingsAsync();
    Task<UserWithTotalDto?> GetUserWithTotalAsync(int id);
}
