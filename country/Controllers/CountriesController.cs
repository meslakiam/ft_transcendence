using country.Data;
using country.Models;
using Microsoft.AspNetCore.Mvc;

namespace country.Controllers;

// A small local copy of https://api.restcountries.com/countries/v5
// Answers look the same: { "data": { "objects": [...], "meta": {...} } }
[ApiController]
[Route("countries/v5")]
public class CountriesController : ControllerBase
{
    // The properties you can use in /countries/v5/{property}/{value}
    private static readonly Dictionary<string, Func<Country, IEnumerable<string>>> Readable =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["names.common"] = c => [c.Names.Common],
            ["names.official"] = c => [c.Names.Official],
            ["codes.alpha_2"] = c => [c.Codes.Alpha2],
            ["codes.alpha_3"] = c => [c.Codes.Alpha3],
            ["codes.ccn3"] = c => [c.Codes.Ccn3],
            ["region"] = c => [c.Region],
            ["subregion"] = c => [c.Subregion],
            ["capitals"] = c => c.Capitals.Select(capital => capital.Name),
            ["borders"] = c => c.Borders,
            ["currencies"] = c => c.Currencies.Select(currency => currency.Code),
            ["languages"] = c => c.Languages.Select(language => language.Name),
            ["calling_codes"] = c => c.CallingCodes,
            ["landlocked"] = c => [c.Landlocked ? "true" : "false"],
        };

    // GET /countries/v5?limit=25&offset=0
    [HttpGet]
    public IActionResult List(int limit = 25, int offset = 0)
    {
        return Page(CountriesData.All, limit, offset);
    }

    // GET /countries/v5/names.common/Morocco
    // GET /countries/v5/codes.alpha_3/MAR
    // Exact match, not case-sensitive. "+" and "%20" both mean a space.
    // 404 when the property is unknown or when no country matches the value.
    [HttpGet("{property}/{value}")]
    public async Task<IActionResult> ReadByProperty(string property, string value, int limit = 25, int offset = 0)
    {
        // Slow answer on purpose (10 seconds), to see async code waiting
        await Task.Delay(TimeSpan.FromSeconds(10));

        if (!Readable.TryGetValue(property, out var getValues))
            return NotFound(Error($"'{property}' is not a readable property. Use one of: {string.Join(", ", Readable.Keys)}."));

        value = value.Replace('+', ' ');
        var matches = CountriesData.All.Where(c =>
            getValues(c).Any(v => string.Equals(v, value, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        // No country has this value (e.g. /names.common/wrongCountry) -> 404
        if (matches.Count == 0)
            return NotFound(Error($"No country found with {property} = '{value}'."));

        return Page(matches, limit, offset);
    }

    private IActionResult Page(IEnumerable<Country> countries, int limit, int offset)
    {
        if (limit < 1 || limit > 500)
            return BadRequest(Error("Limit must be an integer between 1 and 500."));
        if (offset < 0)
            return BadRequest(Error("Offset must be 0 or more."));

        var all = countries.ToList();
        var objects = all.Skip(offset).Take(limit).ToList();

        return Ok(new
        {
            data = new
            {
                objects,
                meta = new
                {
                    total = all.Count,
                    count = objects.Count,
                    limit,
                    offset,
                    more = offset + objects.Count < all.Count,
                },
            },
        });
    }

    private static object Error(string message) => new { errors = new[] { new { message } } };
}
