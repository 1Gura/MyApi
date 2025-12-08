namespace MyApi.Models;

public class Spending
{
    public int Id { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }

    // FK
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
