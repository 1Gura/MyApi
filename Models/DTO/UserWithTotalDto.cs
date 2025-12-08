namespace MyApi.Dto;

public class UserWithTotalDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public decimal TotalSpent { get; set; }
}
