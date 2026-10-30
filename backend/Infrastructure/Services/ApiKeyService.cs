using Core.Interfaces;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services;

public class ApiKeyService : IApiKeyService
{
    public string GenerateApiKey()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        string text = WebEncoders.Base64UrlEncode(bytes);
        return text;
    }
    public string HashApiKey(string key)
    {
        var bytes = Encoding.UTF8.GetBytes(key);
        var hash = SHA256.HashData(bytes);
        string hashedStr = Convert.ToBase64String(hash);
        return hashedStr;
    }
}