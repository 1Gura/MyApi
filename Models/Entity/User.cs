namespace MyApi.Models;

public class User
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;

    // Навигация
    public List<Spending> Spendings { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();
}
