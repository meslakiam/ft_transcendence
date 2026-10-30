namespace Core.Entities;

public class ApiKeyClient : BaseEntity
{
    public string Name { get; set; } = "";
    public string UserId { get; set; } = "";
    pubilc appUser user { get; set; } = null;
    public string KeyHash { get; set; } = "";
    public bool IsActive { get; set; } = true;
}