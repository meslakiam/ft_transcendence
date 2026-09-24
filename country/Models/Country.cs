using System.Text.Json.Serialization;

namespace country.Models;

// Same shape as a restcountries v5 object (a smaller set of fields).
// Property names become snake_case in JSON (see Program.cs), e.g. CallingCodes -> "calling_codes".
public class Country
{
    public required CountryNames Names { get; init; }
    public required CountryCodes Codes { get; init; }
    public Capital[] Capitals { get; init; } = [];
    public required Flag Flag { get; init; }
    public string Region { get; init; } = "";
    public string Subregion { get; init; } = "";
    public long Population { get; init; }
    public Language[] Languages { get; init; } = [];
    public Currency[] Currencies { get; init; } = [];
    public string[] Borders { get; init; } = [];
    public bool Landlocked { get; init; }
    public required Area Area { get; init; }
    public required Coordinates Coordinates { get; init; }
    public string[] CallingCodes { get; init; } = [];
    public string[] Tlds { get; init; } = [];
    public Dictionary<string, Demonym> Demonyms { get; init; } = [];
}

public class CountryNames
{
    public string Common { get; init; } = "";
    public string Official { get; init; } = "";
    public string[] Alternates { get; init; } = [];
    public Dictionary<string, NameForms> Native { get; init; } = [];
}

public class NameForms
{
    public string Common { get; init; } = "";
    public string Official { get; init; } = "";
}

public class CountryCodes
{
    [JsonPropertyName("alpha_2")] public string Alpha2 { get; init; } = "";
    [JsonPropertyName("alpha_3")] public string Alpha3 { get; init; } = "";
    public string Ccn3 { get; init; } = "";
    public string Cioc { get; init; } = "";
}

public class Capital
{
    public string Name { get; init; } = "";
}

public class Flag
{
    public string Emoji { get; init; } = "";
    public string UrlPng { get; init; } = "";
    public string UrlSvg { get; init; } = "";
}

public class Language
{
    [JsonPropertyName("iso639_3")] public string Iso6393 { get; init; } = "";
    public string Name { get; init; } = "";
}

public class Currency
{
    public string Code { get; init; } = "";
    public string Name { get; init; } = "";
    public string Symbol { get; init; } = "";
}

public class Area
{
    public double Kilometers { get; init; }
    public double Miles { get; init; }
}

public class Coordinates
{
    public double Lat { get; init; }
    public double Lng { get; init; }
}

public class Demonym
{
    public string F { get; init; } = "";
    public string M { get; init; } = "";
}
