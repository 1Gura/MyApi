namespace MyApi.Dto;

public class UserProfileDto
{
    public UserDto User { get; set; } = null!;
    public decimal TotalSpendings { get; set; }
    public decimal AvgSpending { get; set; }
    public SpendingDto? LastSpending { get; set; }
    public List<SpendingDto> Spendings { get; set; } = new();
}
