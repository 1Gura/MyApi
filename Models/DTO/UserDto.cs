namespace MyApi.Dto;

public class UserDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;

    public List<SpendingDto> Spendings { get; set; } = new();
}
