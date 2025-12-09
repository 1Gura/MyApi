using MyApi.Services;
using MyApi.Models.Requests;

public static class UsersEndpoints
{
    public static void MapUsersEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/users")
            .WithTags("Users");

        // -------------------------
        // POST /api/users
        // -------------------------
        group.MapPost("/", async (CreateUserRequest req, IUserService service) =>
        {
            if (string.IsNullOrWhiteSpace(req.FirstName))
                return Results.BadRequest("Name is required");

            if (string.IsNullOrWhiteSpace(req.Email))
                return Results.BadRequest("Email is required");

            var user = await service.CreateUserAsync(req);

            return Results.Created($"/api/users/{user.Id}", user);
        });

        // -------------------------
        // PUT /api/users/{id}
        // -------------------------
        group.MapPut("/{id:int}", async (int id, UpdateUserRequestDto req, IUserService service) =>
        {
            var updated = await service.UpdateAsync(id, req);
            return updated is null ? Results.NotFound("User not found") : Results.Ok(updated);
        });

        // -------------------------
        // DELETE /api/users/{id}
        // -------------------------
        group.MapDelete("/{id:int}", async (int id, IUserService service) =>
        {
            var ok = await service.DeleteAsync(id);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        // -------------------------
        // GET /api/users
        // -------------------------
        group.MapGet("/", async (IUserService service, string? email, int limit = 50, int offset = 0) =>
        {
            var users = await service.GetAllAsync(email ?? "", limit, offset);
            return Results.Ok(users);
        });

        // -------------------------
        // GET /api/users/{id}
        // -------------------------
        group.MapGet("/{id:int}", async (int id, IUserService service) =>
        {
            var user = await service.GetByIdAsync(id);
            return user is null ? Results.NotFound() : Results.Ok(user);
        });

        // -------------------------
        // GET /api/users/users-with-spendings
        // -------------------------
        group.MapGet("/users-with-spendings", async (IUserService service) =>
        {
            var users = await service.GetUsersWithSpendingsAsync();
            return users is null ? Results.NotFound() : Results.Ok(users);
        });

        // -------------------------
        // GET /api/users/with-total/{id}
        // -------------------------
        group.MapGet("/with-total/{id:int}", async (int id, IUserService service) =>
        {
            var user = await service.GetUserWithTotalAsync(id);
            return user is null ? Results.NotFound() : Results.Ok(user);
        });

        // -------------------------
        // GET /api/users/{id}/profile
        // -------------------------
        group.MapGet("/{id:int}/profile", async (int id, IUserService service) =>
        {
            var profile = await service.GetUserProfileAsync(id);
            return profile is null ? Results.NotFound() : Results.Ok(profile);
        });
    }
}
