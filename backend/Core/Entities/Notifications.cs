namespace Core.Entities;

public class Notifications : BaseEntity
{
    public int UserId { get; set; }
    public string Message { get; set; } = "";
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; }
}