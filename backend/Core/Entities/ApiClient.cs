namespace Core.Entities;

public class ApiKeyClient : BaseEntity
{
    public string Name { get; set; } = "";
    public string KeyHash { get; set; } = "";
    public bool IsActive { get; set; } = true;
}