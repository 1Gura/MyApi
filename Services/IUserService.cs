using MyApi.Dto;
using MyApi.Models;
using MyApi.Models.Requests;

namespace MyApi.Services;

public interface IUserService
{
    Task<User> CreateUserAsync(CreateUserRequest request);
    Task<List<UserDto>> GetAllAsync(string email, int limit, int offset);
    Task<UserDto?> GetByIdAsync(int id);

    Task<UserDto?> UpdateAsync(int id, UpdateUserRequestDto req);
    Task<bool> DeleteAsync(int id);
    
    Task<List<UserDto>?> GetUsersWithSpendingsAsync();
    Task<UserWithTotalDto?> GetUserWithTotalAsync(int id);
    Task<UserProfileDto?> GetUserProfileAsync(int userId);

}
