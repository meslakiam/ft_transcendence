using System.Security.Claims;
using System.Text.Encodings.Web;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace API.Authentication;

public class ApiKeyAuthenticationHandler
    : AuthenticationHandler<ApiKeyOptions>
{
    public const string SchemeName = "ApiKey";

    private readonly StoreContext _context;
    private readonly IApiKeyService _apiKeyService;

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<ApiKeyOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        StoreContext context,
        IApiKeyService apiKeyService)
        : base(options, logger, encoder)
    {
        _context = context;
        _apiKeyService = apiKeyService;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // 1. Read the API key from the request header
        if (!Request.Headers.TryGetValue(
                Options.HeaderName, out var providedKey))
        {
            return AuthenticateResult.Fail("API key is missing.");
        }

        // 2. Hash the received key
        var hashedKey = _apiKeyService.HashApiKey(providedKey.ToString());

        // 3. Find an active API key with this hash in the database
        var apiKey = await _context.ApiKeys
            .FirstOrDefaultAsync(k =>
                k.KeyHash == hashedKey && k.IsActive);

        if (apiKey == null)
        {
            return AuthenticateResult.Fail("Invalid API key.");
        }

        // 4. Create claims describing the authenticated program
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, apiKey.Name),
            new Claim(ClaimTypes.NameIdentifier, apiKey.UserId),
            new Claim("ClientType", "ApiKey")
        };

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return AuthenticateResult.Success(ticket);
    }
}