using Microsoft.AspNetCore.Mvc;
using MyApi.Services;
using MyApi.Models;
using MyApi.Data;
using Microsoft.EntityFrameworkCore;
using MyApi.Models.Requests;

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
    // GET /api/users
    // -------------------------
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllAsync();

        return Ok(users);
    }

    // -------------------------
    // GET /api/users/{id}
    // -------------------------
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        return user is null ? NotFound() : Ok(user);
    }
}
