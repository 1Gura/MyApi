using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Models;
using MyApi.Models.Requests;
using MapsterMapper;
using Mapster;
using MyApi.Dto;
using Microsoft.AspNetCore.Mvc;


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

    public async Task<UserDto?> UpdateAsync(int id, UpdateUserRequestDto req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) return null;

        user.FirstName = req.FirstName;
        user.LastName = req.LastName;
        user.Email = req.Email;

        await _db.SaveChangesAsync();

        return user.Adapt<UserDto>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var userHasSpendings = await _db.Spendings.AnyAsync(s => s.UserId == id);
        if (userHasSpendings)
            throw new InvalidOperationException("Cannot delete user with spendings");

        var user = await _db.Users.FindAsync(id);
        if (user is null) return false;

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return true;
    }



    public async Task<List<UserDto>> GetAllAsync(string email, int limit, int offset)
    {
        var q = _db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(email))
            q = q.Where(u => EF.Functions.ILike(u.Email, $"%{email}%"));

        return await q
            .OrderBy(u => u.Id)
            .Skip(offset)
            .Take(limit)
            .ProjectToType<UserDto>()
            .ToListAsync();
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        return await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .ProjectToType<UserDto>()
            .FirstOrDefaultAsync();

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

    public async Task<UserProfileDto?> GetUserProfileAsync(int userId)
    {
        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return null;

        var spendings = await _db.Spendings
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .AsNoTracking()
            .ToListAsync();

        var total = spendings.Sum(s => s.Price);
        var avg = spendings.Any() ? spendings.Average(s => s.Price) : 0;
        var last = spendings.FirstOrDefault();

        return new UserProfileDto
        {
            User = user.Adapt<UserDto>(),
            Spendings = spendings.Adapt<List<SpendingDto>>(),
            TotalSpendings = total,
            AvgSpending = avg,
            LastSpending = last?.Adapt<SpendingDto>()
        };
    }

}
