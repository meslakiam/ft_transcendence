namespace Core.Interfaces;

public interface IApiKeyService
{
    string GenerateApiKey();
    string HashApiKey(string key);
}