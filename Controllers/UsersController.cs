using Microsoft.AspNetCore.Mvc;
using MyApi.Services;
using MyApi.Models;
using MyApi.Data;
using MyApi.Models.Requests;
using MyApi.Dto;

namespace MyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly AppDbContext _db;

    public UsersController(IUserService userService, AppDbContext db)
    {
        _userService = userService;
        _db = db;
    }

    // -------------------------
    // POST /api/users
    // -------------------------
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        // --- Валидация ---
        if (string.IsNullOrWhiteSpace(request.FirstName))
            return BadRequest("Name is required");

        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest("Email is required");

        var user = await _userService.CreateUserAsync(request);

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    // -------------------------
    // PUT /api/users/{id}
    // -------------------------
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequestDto req)
    {
        var newUser = await _userService.UpdateAsync(id, req);

        return newUser is null ? NotFound("User not found") : Ok(newUser);
    }

    // -------------------------
    // DELETE /api/users/{id}
    // -------------------------
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var result = await _userService.DeleteAsync(id);
        return result ? NoContent() : NotFound();
    }

    // -------------------------
    // GET /api/users
    // -------------------------
    [HttpGet]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? email,
        [FromQuery] int limit = 50,
        [FromQuery] int offset = 0)
    {
        var users = await _userService.GetAllAsync(email ?? "", limit, offset);
        return Ok(users);
    }

    // -------------------------
    // GET /api/users/{id}
    // -------------------------
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        return user is null ? NotFound() : Ok(user);
    }

    // -------------------------
    // GET /api/users/users-with-spendings
    // -------------------------
    [HttpGet("users-with-spendings")]
    public async Task<ActionResult<List<UserDto>>> GetUsersWithSpendingsAsync()
    {
        var users = await _userService.GetUsersWithSpendingsAsync();

        return users is null ? NotFound() : Ok(users);
    }

    // GET /api/users/users-with-spendings
    // -------------------------
    [HttpGet("with-total/{id}")]
    public async Task<ActionResult<List<UserDto>>> GetUserWithTotalAsync(int id)
    {
        var user = await _userService.GetUserWithTotalAsync(id);

        return user is null ? NotFound() : Ok(user);
    }

    [HttpGet("{id}/profile")]
    public async Task<ActionResult<UserProfileDto>> GetUserProfileAsync(int id)
    {
        var profile = await _userService.GetUserProfileAsync(id);

        return profile is null ? NotFound() : Ok(profile);
    }

}
