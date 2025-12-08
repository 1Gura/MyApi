using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Models;
using MyApi.Models.Requests;
using MapsterMapper;
using Mapster;
using MyApi.Dto;


namespace MyApi.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;


    public UserService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<User> CreateUserAsync(CreateUserRequest request)
    {
        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return user;
    }

    public async Task<List<User>> GetAllAsync()
    {
        // return await _db.Users
        //     .OrderBy(u => u.Id)
        //     .ToListAsync();


        var users = await _db.Users
        .AsNoTracking()
        .OrderBy(u => u.Id)
        .ToListAsync();

        return users;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _db.Users.FindAsync(id);
    }

    public async Task<User?> GetUserByEmail(string email)
    {
        return await (
            from u in _db.Users
            where u.Email == email
            select u
        )
        .AsNoTracking()
        .FirstOrDefaultAsync();
    }

    public async Task<List<UserDto>?> GetUsersWithSpendingsAsync()
    {
        var users = await _db.Users
            .Include(u => u.Spendings)
            .AsSplitQuery()
            .ToListAsync();

        return users.Adapt<List<UserDto>>();
    }

    public async Task<UserWithTotalDto?> GetUserWithTotalAsync(int id)
    {
        var user = await _db.Users
        .Where(u => u.Id == id)
        .Select(u => new UserWithTotalDto
        {
            Id = u.Id,
            Email = u.Email,
            FirstName = u.FirstName,
            LastName = u.LastName,
            TotalSpent = u.Spendings.Sum(s => (decimal?)s.Price) ?? 0
        })
        .FirstOrDefaultAsync();


        return user.Adapt<UserWithTotalDto>();
    }
}
