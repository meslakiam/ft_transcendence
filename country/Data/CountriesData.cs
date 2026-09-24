// Generated data: 250 countries, sorted by names.common (like restcountries).
// Sources: github.com/mledoze/countries + World Bank population (latest year).
using country.Models;

namespace country.Data;

public static class CountriesData
{
    public static readonly Country[] All =
    [
        new Country
        {
            Names = new()
            {
                Common = "Afghanistan",
                Official = "Islamic Republic of Afghanistan",
                Alternates = ["Afġānistān"],
                Native = new()
                {
                    ["prs"] = new() { Common = "افغانستان", Official = "جمهوری اسلامی افغانستان" },
                    ["pus"] = new() { Common = "افغانستان", Official = "د افغانستان اسلامي جمهوریت" },
                    ["tuk"] = new() { Common = "Owganystan", Official = "Owganystan Yslam Respublikasy" },
                },
            },
            Codes = new() { Alpha2 = "AF", Alpha3 = "AFG", Ccn3 = "004", Cioc = "AFG" },
            Capitals = [new() { Name = "Kabul" }],
            Flag = new()
            {
                Emoji = "🇦🇫",
                UrlPng = "https://flags.restcountries.com/v5/w640/af.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/af.svg",
            },
            Region = "Asia",
            Subregion = "Southern Asia",
            Population = 43844111,
            Languages = [new() { Iso6393 = "prs", Name = "Dari" }, new() { Iso6393 = "pus", Name = "Pashto" }, new() { Iso6393 = "tuk", Name = "Turkmen" }],
            Currencies = [new() { Code = "AFN", Name = "Afghan afghani", Symbol = "؋" }],
            Borders = ["IRN", "PAK", "TKM", "UZB", "TJK", "CHN"],
            Landlocked = true,
            Area = new() { Kilometers = 652230, Miles = 251827.3 },
            Coordinates = new() { Lat = 33, Lng = 65 },
            CallingCodes = ["93"],
            Tlds = [".af"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Afghan", M = "Afghan" },
                ["fra"] = new() { F = "Afghane", M = "Afghan" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Albania",
                Official = "Republic of Albania",
                Alternates = ["Shqipëri", "Shqipëria", "Shqipnia"],
                Native = new()
                {
                    ["sqi"] = new() { Common = "Shqipëria", Official = "Republika e Shqipërisë" },
                },
            },
            Codes = new() { Alpha2 = "AL", Alpha3 = "ALB", Ccn3 = "008", Cioc = "ALB" },
            Capitals = [new() { Name = "Tirana" }],
            Flag = new()
            {
                Emoji = "🇦🇱",
                UrlPng = "https://flags.restcountries.com/v5/w640/al.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/al.svg",
            },
            Region = "Europe",
            Subregion = "Southeast Europe",
            Population = 2349580,
            Languages = [new() { Iso6393 = "sqi", Name = "Albanian" }],
            Currencies = [new() { Code = "ALL", Name = "Albanian lek", Symbol = "L" }],
            Borders = ["MNE", "GRC", "MKD", "UNK"],
            Landlocked = false,
            Area = new() { Kilometers = 28748, Miles = 11099.7 },
            Coordinates = new() { Lat = 41, Lng = 20 },
            CallingCodes = ["355"],
            Tlds = [".al"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Albanian", M = "Albanian" },
                ["fra"] = new() { F = "Albanaise", M = "Albanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Algeria",
                Official = "People's Democratic Republic of Algeria",
                Alternates = ["Dzayer", "Algérie"],
                Native = new()
                {
                    ["ara"] = new() { Common = "الجزائر", Official = "الجمهورية الديمقراطية الشعبية الجزائرية" },
                },
            },
            Codes = new() { Alpha2 = "DZ", Alpha3 = "DZA", Ccn3 = "012", Cioc = "ALG" },
            Capitals = [new() { Name = "Algiers" }],
            Flag = new()
            {
                Emoji = "🇩🇿",
                UrlPng = "https://flags.restcountries.com/v5/w640/dz.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/dz.svg",
            },
            Region = "Africa",
            Subregion = "Northern Africa",
            Population = 47435312,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "DZD", Name = "Algerian dinar", Symbol = "د.ج" }],
            Borders = ["TUN", "LBY", "NER", "ESH", "MRT", "MLI", "MAR"],
            Landlocked = false,
            Area = new() { Kilometers = 2381741, Miles = 919595 },
            Coordinates = new() { Lat = 28, Lng = 3 },
            CallingCodes = ["213"],
            Tlds = [".dz", "الجزائر."],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Algerian", M = "Algerian" },
                ["fra"] = new() { F = "Algérienne", M = "Algérien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "American Samoa",
                Official = "American Samoa",
                Alternates = ["Amerika Sāmoa", "Amelika Sāmoa", "Sāmoa Amelika"],
                Native = new()
                {
                    ["eng"] = new() { Common = "American Samoa", Official = "American Samoa" },
                    ["smo"] = new() { Common = "Sāmoa Amelika", Official = "Sāmoa Amelika" },
                },
            },
            Codes = new() { Alpha2 = "AS", Alpha3 = "ASM", Ccn3 = "016", Cioc = "ASA" },
            Capitals = [new() { Name = "Pago Pago" }],
            Flag = new()
            {
                Emoji = "🇦🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/as.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/as.svg",
            },
            Region = "Oceania",
            Subregion = "Polynesia",
            Population = 46029,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "smo", Name = "Samoan" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 199, Miles = 76.8 },
            Coordinates = new() { Lat = -14.33333333, Lng = -170 },
            CallingCodes = ["1684"],
            Tlds = [".as"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "American Samoan", M = "American Samoan" },
                ["fra"] = new() { F = "Samoane", M = "Samoan" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Andorra",
                Official = "Principality of Andorra",
                Alternates = ["Principat d'Andorra"],
                Native = new()
                {
                    ["cat"] = new() { Common = "Andorra", Official = "Principat d'Andorra" },
                },
            },
            Codes = new() { Alpha2 = "AD", Alpha3 = "AND", Ccn3 = "020", Cioc = "AND" },
            Capitals = [new() { Name = "Andorra la Vella" }],
            Flag = new()
            {
                Emoji = "🇦🇩",
                UrlPng = "https://flags.restcountries.com/v5/w640/ad.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ad.svg",
            },
            Region = "Europe",
            Subregion = "Southern Europe",
            Population = 82904,
            Languages = [new() { Iso6393 = "cat", Name = "Catalan" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["FRA", "ESP"],
            Landlocked = true,
            Area = new() { Kilometers = 468, Miles = 180.7 },
            Coordinates = new() { Lat = 42.5, Lng = 1.5 },
            CallingCodes = ["376"],
            Tlds = [".ad"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Andorran", M = "Andorran" },
                ["fra"] = new() { F = "Andorrane", M = "Andorran" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Angola",
                Official = "Republic of Angola",
                Alternates = ["República de Angola", "ʁɛpublika de an'ɡɔla"],
                Native = new()
                {
                    ["por"] = new() { Common = "Angola", Official = "República de Angola" },
                },
            },
            Codes = new() { Alpha2 = "AO", Alpha3 = "AGO", Ccn3 = "024", Cioc = "ANG" },
            Capitals = [new() { Name = "Luanda" }],
            Flag = new()
            {
                Emoji = "🇦🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/ao.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ao.svg",
            },
            Region = "Africa",
            Subregion = "Middle Africa",
            Population = 39040039,
            Languages = [new() { Iso6393 = "por", Name = "Portuguese" }],
            Currencies = [new() { Code = "AOA", Name = "Angolan kwanza", Symbol = "Kz" }],
            Borders = ["COG", "COD", "ZMB", "NAM"],
            Landlocked = false,
            Area = new() { Kilometers = 1246700, Miles = 481353.4 },
            Coordinates = new() { Lat = -12.5, Lng = 18.5 },
            CallingCodes = ["244"],
            Tlds = [".ao"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Angolan", M = "Angolan" },
                ["fra"] = new() { F = "Angolaise", M = "Angolais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Anguilla",
                Official = "Anguilla",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Anguilla", Official = "Anguilla" },
                },
            },
            Codes = new() { Alpha2 = "AI", Alpha3 = "AIA", Ccn3 = "660", Cioc = "" },
            Capitals = [new() { Name = "The Valley" }],
            Flag = new()
            {
                Emoji = "🇦🇮",
                UrlPng = "https://flags.restcountries.com/v5/w640/ai.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ai.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 15899,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "XCD", Name = "Eastern Caribbean dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 91, Miles = 35.1 },
            Coordinates = new() { Lat = 18.25, Lng = -63.16666666 },
            CallingCodes = ["1264"],
            Tlds = [".ai"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Anguillian", M = "Anguillian" },
                ["fra"] = new() { F = "Anguillane", M = "Anguillan" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Antarctica",
                Official = "Antarctica",
                Alternates = [],
            },
            Codes = new() { Alpha2 = "AQ", Alpha3 = "ATA", Ccn3 = "010", Cioc = "" },
            Capitals = [],
            Flag = new()
            {
                Emoji = "🇦🇶",
                UrlPng = "https://flags.restcountries.com/v5/w640/aq.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/aq.svg",
            },
            Region = "Antarctic",
            Subregion = "",
            Population = 0,
            Languages = [],
            Currencies = [],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 14000000, Miles = 5405428 },
            Coordinates = new() { Lat = -90, Lng = 0 },
            CallingCodes = [],
            Tlds = [".aq"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Antarctican", M = "Antarctican" },
                ["fra"] = new() { F = "Antarcticaine", M = "Antarcticain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Antigua and Barbuda",
                Official = "Antigua and Barbuda",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Antigua and Barbuda", Official = "Antigua and Barbuda" },
                },
            },
            Codes = new() { Alpha2 = "AG", Alpha3 = "ATG", Ccn3 = "028", Cioc = "ANT" },
            Capitals = [new() { Name = "Saint John's" }],
            Flag = new()
            {
                Emoji = "🇦🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/ag.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ag.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 94209,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "XCD", Name = "Eastern Caribbean dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 442, Miles = 170.7 },
            Coordinates = new() { Lat = 17.05, Lng = -61.8 },
            CallingCodes = ["1268"],
            Tlds = [".ag"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Antiguan, Barbudan", M = "Antiguan, Barbudan" },
                ["fra"] = new() { F = "Antiguaise et barbudienne", M = "Antiguaise et barbudien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Argentina",
                Official = "Argentine Republic",
                Alternates = ["República Argentina"],
                Native = new()
                {
                    ["grn"] = new() { Common = "Argentina", Official = "Argentine Republic" },
                    ["spa"] = new() { Common = "Argentina", Official = "República Argentina" },
                },
            },
            Codes = new() { Alpha2 = "AR", Alpha3 = "ARG", Ccn3 = "032", Cioc = "ARG" },
            Capitals = [new() { Name = "Buenos Aires" }],
            Flag = new()
            {
                Emoji = "🇦🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/ar.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ar.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 45851378,
            Languages = [new() { Iso6393 = "grn", Name = "Guaraní" }, new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "ARS", Name = "Argentine peso", Symbol = "$" }],
            Borders = ["BOL", "BRA", "CHL", "PRY", "URY"],
            Landlocked = false,
            Area = new() { Kilometers = 2780400, Miles = 1073518 },
            Coordinates = new() { Lat = -34, Lng = -64 },
            CallingCodes = ["54"],
            Tlds = [".ar"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Argentine", M = "Argentine" },
                ["fra"] = new() { F = "Argentine", M = "Argentin" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Armenia",
                Official = "Republic of Armenia",
                Alternates = ["Hayastan", "Հայաստանի Հանրապետություն"],
                Native = new()
                {
                    ["hye"] = new() { Common = "Հայաստան", Official = "Հայաստանի Հանրապետություն" },
                },
            },
            Codes = new() { Alpha2 = "AM", Alpha3 = "ARM", Ccn3 = "051", Cioc = "ARM" },
            Capitals = [new() { Name = "Yerevan" }],
            Flag = new()
            {
                Emoji = "🇦🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/am.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/am.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 3086700,
            Languages = [new() { Iso6393 = "hye", Name = "Armenian" }],
            Currencies = [new() { Code = "AMD", Name = "Armenian dram", Symbol = "֏" }],
            Borders = ["AZE", "GEO", "IRN", "TUR"],
            Landlocked = true,
            Area = new() { Kilometers = 29743, Miles = 11483.8 },
            Coordinates = new() { Lat = 40, Lng = 45 },
            CallingCodes = ["374"],
            Tlds = [".am"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Armenian", M = "Armenian" },
                ["fra"] = new() { F = "Arménienne", M = "Arménien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Aruba",
                Official = "Aruba",
                Alternates = [],
                Native = new()
                {
                    ["nld"] = new() { Common = "Aruba", Official = "Aruba" },
                    ["pap"] = new() { Common = "Aruba", Official = "Aruba" },
                },
            },
            Codes = new() { Alpha2 = "AW", Alpha3 = "ABW", Ccn3 = "533", Cioc = "ARU" },
            Capitals = [new() { Name = "Oranjestad" }],
            Flag = new()
            {
                Emoji = "🇦🇼",
                UrlPng = "https://flags.restcountries.com/v5/w640/aw.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/aw.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 108785,
            Languages = [new() { Iso6393 = "nld", Name = "Dutch" }, new() { Iso6393 = "pap", Name = "Papiamento" }],
            Currencies = [new() { Code = "AWG", Name = "Aruban florin", Symbol = "ƒ" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 180, Miles = 69.5 },
            Coordinates = new() { Lat = 12.5, Lng = -69.96666666 },
            CallingCodes = ["297"],
            Tlds = [".aw"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Aruban", M = "Aruban" },
                ["fra"] = new() { F = "Arubaise", M = "Arubais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Australia",
                Official = "Commonwealth of Australia",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Australia", Official = "Commonwealth of Australia" },
                },
            },
            Codes = new() { Alpha2 = "AU", Alpha3 = "AUS", Ccn3 = "036", Cioc = "AUS" },
            Capitals = [new() { Name = "Canberra" }],
            Flag = new()
            {
                Emoji = "🇦🇺",
                UrlPng = "https://flags.restcountries.com/v5/w640/au.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/au.svg",
            },
            Region = "Oceania",
            Subregion = "Australia and New Zealand",
            Population = 27614411,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "AUD", Name = "Australian dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 7692024, Miles = 2969905.9 },
            Coordinates = new() { Lat = -27, Lng = 133 },
            CallingCodes = ["61"],
            Tlds = [".au"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Australian", M = "Australian" },
                ["fra"] = new() { F = "Australienne", M = "Australien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Austria",
                Official = "Republic of Austria",
                Alternates = ["Osterreich", "Oesterreich"],
                Native = new()
                {
                    ["bar"] = new() { Common = "Österreich", Official = "Republik Österreich" },
                },
            },
            Codes = new() { Alpha2 = "AT", Alpha3 = "AUT", Ccn3 = "040", Cioc = "AUT" },
            Capitals = [new() { Name = "Vienna" }],
            Flag = new()
            {
                Emoji = "🇦🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/at.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/at.svg",
            },
            Region = "Europe",
            Subregion = "Central Europe",
            Population = 9208163,
            Languages = [new() { Iso6393 = "bar", Name = "Austro-Bavarian German" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["CZE", "DEU", "HUN", "ITA", "LIE", "SVK", "SVN", "CHE"],
            Landlocked = true,
            Area = new() { Kilometers = 83871, Miles = 32382.8 },
            Coordinates = new() { Lat = 47.33333333, Lng = 13.33333333 },
            CallingCodes = ["43"],
            Tlds = [".at"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Austrian", M = "Austrian" },
                ["fra"] = new() { F = "Autrichienne", M = "Autrichien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Azerbaijan",
                Official = "Republic of Azerbaijan",
                Alternates = ["Azərbaycan Respublikası"],
                Native = new()
                {
                    ["aze"] = new() { Common = "Azərbaycan", Official = "Azərbaycan Respublikası" },
                    ["rus"] = new() { Common = "Азербайджан", Official = "Азербайджанская Республика" },
                },
            },
            Codes = new() { Alpha2 = "AZ", Alpha3 = "AZE", Ccn3 = "031", Cioc = "AZE" },
            Capitals = [new() { Name = "Baku" }],
            Flag = new()
            {
                Emoji = "🇦🇿",
                UrlPng = "https://flags.restcountries.com/v5/w640/az.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/az.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 10246996,
            Languages = [new() { Iso6393 = "aze", Name = "Azerbaijani" }, new() { Iso6393 = "rus", Name = "Russian" }],
            Currencies = [new() { Code = "AZN", Name = "Azerbaijani manat", Symbol = "₼" }],
            Borders = ["ARM", "GEO", "IRN", "RUS", "TUR"],
            Landlocked = true,
            Area = new() { Kilometers = 86600, Miles = 33436.4 },
            Coordinates = new() { Lat = 40.5, Lng = 47.5 },
            CallingCodes = ["994"],
            Tlds = [".az"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Azerbaijani", M = "Azerbaijani" },
                ["fra"] = new() { F = "Azerbaïdjanaise", M = "Azerbaïdjanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Bahamas",
                Official = "Commonwealth of the Bahamas",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Bahamas", Official = "Commonwealth of the Bahamas" },
                },
            },
            Codes = new() { Alpha2 = "BS", Alpha3 = "BHS", Ccn3 = "044", Cioc = "BAH" },
            Capitals = [new() { Name = "Nassau" }],
            Flag = new()
            {
                Emoji = "🇧🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/bs.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bs.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 403033,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "BSD", Name = "Bahamian dollar", Symbol = "$" }, new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 13943, Miles = 5383.4 },
            Coordinates = new() { Lat = 24.25, Lng = -76 },
            CallingCodes = ["1242"],
            Tlds = [".bs"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Bahamian", M = "Bahamian" },
                ["fra"] = new() { F = "Bahamienne", M = "Bahamien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Bahrain",
                Official = "Kingdom of Bahrain",
                Alternates = ["Mamlakat al-Baḥrayn"],
                Native = new()
                {
                    ["ara"] = new() { Common = "البحرين", Official = "مملكة البحرين" },
                },
            },
            Codes = new() { Alpha2 = "BH", Alpha3 = "BHR", Ccn3 = "048", Cioc = "BRN" },
            Capitals = [new() { Name = "Manama" }],
            Flag = new()
            {
                Emoji = "🇧🇭",
                UrlPng = "https://flags.restcountries.com/v5/w640/bh.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bh.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 1600366,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "BHD", Name = "Bahraini dinar", Symbol = ".د.ب" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 765, Miles = 295.4 },
            Coordinates = new() { Lat = 26, Lng = 50.55 },
            CallingCodes = ["973"],
            Tlds = [".bh"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Bahraini", M = "Bahraini" },
                ["fra"] = new() { F = "Bahreïnienne", M = "Bahreïnien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Bangladesh",
                Official = "People's Republic of Bangladesh",
                Alternates = ["Gônôprôjatôntri Bangladesh"],
                Native = new()
                {
                    ["ben"] = new() { Common = "বাংলাদেশ", Official = "বাংলাদেশ গণপ্রজাতন্ত্রী" },
                },
            },
            Codes = new() { Alpha2 = "BD", Alpha3 = "BGD", Ccn3 = "050", Cioc = "BAN" },
            Capitals = [new() { Name = "Dhaka" }],
            Flag = new()
            {
                Emoji = "🇧🇩",
                UrlPng = "https://flags.restcountries.com/v5/w640/bd.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bd.svg",
            },
            Region = "Asia",
            Subregion = "Southern Asia",
            Population = 175686899,
            Languages = [new() { Iso6393 = "ben", Name = "Bengali" }],
            Currencies = [new() { Code = "BDT", Name = "Bangladeshi taka", Symbol = "৳" }],
            Borders = ["MMR", "IND"],
            Landlocked = false,
            Area = new() { Kilometers = 147570, Miles = 56977.1 },
            Coordinates = new() { Lat = 24, Lng = 90 },
            CallingCodes = ["880"],
            Tlds = [".bd"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Bangladeshi", M = "Bangladeshi" },
                ["fra"] = new() { F = "Bangladaise", M = "Bangladais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Barbados",
                Official = "Barbados",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Barbados", Official = "Barbados" },
                },
            },
            Codes = new() { Alpha2 = "BB", Alpha3 = "BRB", Ccn3 = "052", Cioc = "BAR" },
            Capitals = [new() { Name = "Bridgetown" }],
            Flag = new()
            {
                Emoji = "🇧🇧",
                UrlPng = "https://flags.restcountries.com/v5/w640/bb.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bb.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 282623,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "BBD", Name = "Barbadian dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 430, Miles = 166 },
            Coordinates = new() { Lat = 13.16666666, Lng = -59.53333333 },
            CallingCodes = ["1246"],
            Tlds = [".bb"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Barbadian", M = "Barbadian" },
                ["fra"] = new() { F = "Barbadienne", M = "Barbadien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Belarus",
                Official = "Republic of Belarus",
                Alternates = ["Bielaruś", "Белоруссия", "Республика Белоруссия"],
                Native = new()
                {
                    ["bel"] = new() { Common = "Белару́сь", Official = "Рэспубліка Беларусь" },
                    ["rus"] = new() { Common = "Беларусь", Official = "Республика Беларусь" },
                },
            },
            Codes = new() { Alpha2 = "BY", Alpha3 = "BLR", Ccn3 = "112", Cioc = "BLR" },
            Capitals = [new() { Name = "Minsk" }],
            Flag = new()
            {
                Emoji = "🇧🇾",
                UrlPng = "https://flags.restcountries.com/v5/w640/by.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/by.svg",
            },
            Region = "Europe",
            Subregion = "Eastern Europe",
            Population = 9085991,
            Languages = [new() { Iso6393 = "bel", Name = "Belarusian" }, new() { Iso6393 = "rus", Name = "Russian" }],
            Currencies = [new() { Code = "BYN", Name = "Belarusian ruble", Symbol = "Br" }],
            Borders = ["LVA", "LTU", "POL", "RUS", "UKR"],
            Landlocked = true,
            Area = new() { Kilometers = 207600, Miles = 80154.8 },
            Coordinates = new() { Lat = 53, Lng = 28 },
            CallingCodes = ["375"],
            Tlds = [".by"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Belarusian", M = "Belarusian" },
                ["fra"] = new() { F = "Biélorusse", M = "Biélorusse" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Belgium",
                Official = "Kingdom of Belgium",
                Alternates = ["België", "Belgie", "Belgien", "Belgique", "Koninkrijk België", "Royaume de Belgique", "Königreich Belgien"],
                Native = new()
                {
                    ["deu"] = new() { Common = "Belgien", Official = "Königreich Belgien" },
                    ["fra"] = new() { Common = "Belgique", Official = "Royaume de Belgique" },
                    ["nld"] = new() { Common = "België", Official = "Koninkrijk België" },
                },
            },
            Codes = new() { Alpha2 = "BE", Alpha3 = "BEL", Ccn3 = "056", Cioc = "BEL" },
            Capitals = [new() { Name = "Brussels" }],
            Flag = new()
            {
                Emoji = "🇧🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/be.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/be.svg",
            },
            Region = "Europe",
            Subregion = "Western Europe",
            Population = 11941781,
            Languages = [new() { Iso6393 = "deu", Name = "German" }, new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "nld", Name = "Dutch" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["FRA", "DEU", "LUX", "NLD"],
            Landlocked = false,
            Area = new() { Kilometers = 30528, Miles = 11786.9 },
            Coordinates = new() { Lat = 50.83333333, Lng = 4 },
            CallingCodes = ["32"],
            Tlds = [".be"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Belgian", M = "Belgian" },
                ["fra"] = new() { F = "Belge", M = "Belge" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Belize",
                Official = "Belize",
                Alternates = [],
                Native = new()
                {
                    ["bjz"] = new() { Common = "Belize", Official = "Belize" },
                    ["eng"] = new() { Common = "Belize", Official = "Belize" },
                    ["spa"] = new() { Common = "Belice", Official = "Belice" },
                },
            },
            Codes = new() { Alpha2 = "BZ", Alpha3 = "BLZ", Ccn3 = "084", Cioc = "BIZ" },
            Capitals = [new() { Name = "Belmopan" }],
            Flag = new()
            {
                Emoji = "🇧🇿",
                UrlPng = "https://flags.restcountries.com/v5/w640/bz.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bz.svg",
            },
            Region = "Americas",
            Subregion = "Central America",
            Population = 422924,
            Languages = [new() { Iso6393 = "bjz", Name = "Belizean Creole" }, new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "BZD", Name = "Belize dollar", Symbol = "$" }],
            Borders = ["GTM", "MEX"],
            Landlocked = false,
            Area = new() { Kilometers = 22966, Miles = 8867.2 },
            Coordinates = new() { Lat = 17.25, Lng = -88.75 },
            CallingCodes = ["501"],
            Tlds = [".bz"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Belizean", M = "Belizean" },
                ["fra"] = new() { F = "Bélizienne", M = "Bélizien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Benin",
                Official = "Republic of Benin",
                Alternates = ["République du Bénin"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Bénin", Official = "République du Bénin" },
                },
            },
            Codes = new() { Alpha2 = "BJ", Alpha3 = "BEN", Ccn3 = "204", Cioc = "BEN" },
            Capitals = [new() { Name = "Porto-Novo" }],
            Flag = new()
            {
                Emoji = "🇧🇯",
                UrlPng = "https://flags.restcountries.com/v5/w640/bj.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bj.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 14814460,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XOF", Name = "West African CFA franc", Symbol = "Fr" }],
            Borders = ["BFA", "NER", "NGA", "TGO"],
            Landlocked = false,
            Area = new() { Kilometers = 112622, Miles = 43483.6 },
            Coordinates = new() { Lat = 9.5, Lng = 2.25 },
            CallingCodes = ["229"],
            Tlds = [".bj"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Beninese", M = "Beninese" },
                ["fra"] = new() { F = "Béninoise", M = "Béninois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Bermuda",
                Official = "Bermuda",
                Alternates = ["The Islands of Bermuda", "The Bermudas", "Somers Isles"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Bermuda", Official = "Bermuda" },
                },
            },
            Codes = new() { Alpha2 = "BM", Alpha3 = "BMU", Ccn3 = "060", Cioc = "BER" },
            Capitals = [new() { Name = "Hamilton" }],
            Flag = new()
            {
                Emoji = "🇧🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/bm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bm.svg",
            },
            Region = "Americas",
            Subregion = "North America",
            Population = 64555,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "BMD", Name = "Bermudian dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 54, Miles = 20.8 },
            Coordinates = new() { Lat = 32.33333333, Lng = -64.75 },
            CallingCodes = ["1441"],
            Tlds = [".bm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Bermudian", M = "Bermudian" },
                ["fra"] = new() { F = "Bermudienne", M = "Bermudien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Bhutan",
                Official = "Kingdom of Bhutan",
                Alternates = [],
                Native = new()
                {
                    ["dzo"] = new() { Common = "འབྲུག་ཡུལ་", Official = "འབྲུག་རྒྱལ་ཁབ་" },
                },
            },
            Codes = new() { Alpha2 = "BT", Alpha3 = "BTN", Ccn3 = "064", Cioc = "BHU" },
            Capitals = [new() { Name = "Thimphu" }],
            Flag = new()
            {
                Emoji = "🇧🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/bt.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bt.svg",
            },
            Region = "Asia",
            Subregion = "Southern Asia",
            Population = 796682,
            Languages = [new() { Iso6393 = "dzo", Name = "Dzongkha" }],
            Currencies = [new() { Code = "BTN", Name = "Bhutanese ngultrum", Symbol = "Nu." }, new() { Code = "INR", Name = "Indian rupee", Symbol = "₹" }],
            Borders = ["CHN", "IND"],
            Landlocked = true,
            Area = new() { Kilometers = 38394, Miles = 14824 },
            Coordinates = new() { Lat = 27.5, Lng = 90.5 },
            CallingCodes = ["975"],
            Tlds = [".bt"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Bhutanese", M = "Bhutanese" },
                ["fra"] = new() { F = "Bhoutanaise", M = "Bhoutanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Bolivia",
                Official = "Plurinational State of Bolivia",
                Alternates = ["Buliwya", "Wuliwya", "Bolivia, Plurinational State of", "Estado Plurinacional de Bolivia", "Buliwya Mamallaqta", "Wuliwya Suyu", "Tetã Volívia"],
                Native = new()
                {
                    ["aym"] = new() { Common = "Wuliwya", Official = "Wuliwya Suyu" },
                    ["grn"] = new() { Common = "Volívia", Official = "Tetã Volívia" },
                    ["que"] = new() { Common = "Buliwya", Official = "Buliwya Mamallaqta" },
                    ["spa"] = new() { Common = "Bolivia", Official = "Estado Plurinacional de Bolivia" },
                },
            },
            Codes = new() { Alpha2 = "BO", Alpha3 = "BOL", Ccn3 = "068", Cioc = "BOL" },
            Capitals = [new() { Name = "Sucre" }],
            Flag = new()
            {
                Emoji = "🇧🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/bo.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bo.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 12581843,
            Languages = [new() { Iso6393 = "aym", Name = "Aymara" }, new() { Iso6393 = "grn", Name = "Guaraní" }, new() { Iso6393 = "que", Name = "Quechua" }, new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "BOB", Name = "Bolivian boliviano", Symbol = "Bs." }],
            Borders = ["ARG", "BRA", "CHL", "PRY", "PER"],
            Landlocked = true,
            Area = new() { Kilometers = 1098581, Miles = 424164.3 },
            Coordinates = new() { Lat = -17, Lng = -65 },
            CallingCodes = ["591"],
            Tlds = [".bo"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Bolivian", M = "Bolivian" },
                ["fra"] = new() { F = "Bolivienne", M = "Bolivien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Bosnia and Herzegovina",
                Official = "Bosnia and Herzegovina",
                Alternates = ["Bosnia-Herzegovina", "Босна и Херцеговина"],
                Native = new()
                {
                    ["bos"] = new() { Common = "Bosna i Hercegovina", Official = "Bosna i Hercegovina" },
                    ["hrv"] = new() { Common = "Bosna i Hercegovina", Official = "Bosna i Hercegovina" },
                    ["srp"] = new() { Common = "Боснa и Херцеговина", Official = "Боснa и Херцеговина" },
                },
            },
            Codes = new() { Alpha2 = "BA", Alpha3 = "BIH", Ccn3 = "070", Cioc = "BIH" },
            Capitals = [new() { Name = "Sarajevo" }],
            Flag = new()
            {
                Emoji = "🇧🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/ba.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ba.svg",
            },
            Region = "Europe",
            Subregion = "Southeast Europe",
            Population = 3140095,
            Languages = [new() { Iso6393 = "bos", Name = "Bosnian" }, new() { Iso6393 = "hrv", Name = "Croatian" }, new() { Iso6393 = "srp", Name = "Serbian" }],
            Currencies = [new() { Code = "BAM", Name = "Bosnia and Herzegovina convertible mark", Symbol = "KM" }],
            Borders = ["HRV", "MNE", "SRB"],
            Landlocked = false,
            Area = new() { Kilometers = 51209, Miles = 19771.9 },
            Coordinates = new() { Lat = 44, Lng = 18 },
            CallingCodes = ["387"],
            Tlds = [".ba"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Bosnian, Herzegovinian", M = "Bosnian, Herzegovinian" },
                ["fra"] = new() { F = "Bosnienne", M = "Bosnien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Botswana",
                Official = "Republic of Botswana",
                Alternates = ["Lefatshe la Botswana"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Botswana", Official = "Republic of Botswana" },
                    ["tsn"] = new() { Common = "Botswana", Official = "Lefatshe la Botswana" },
                },
            },
            Codes = new() { Alpha2 = "BW", Alpha3 = "BWA", Ccn3 = "072", Cioc = "BOT" },
            Capitals = [new() { Name = "Gaborone" }],
            Flag = new()
            {
                Emoji = "🇧🇼",
                UrlPng = "https://flags.restcountries.com/v5/w640/bw.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bw.svg",
            },
            Region = "Africa",
            Subregion = "Southern Africa",
            Population = 2562122,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "tsn", Name = "Tswana" }],
            Currencies = [new() { Code = "BWP", Name = "Botswana pula", Symbol = "P" }],
            Borders = ["NAM", "ZAF", "ZMB", "ZWE"],
            Landlocked = true,
            Area = new() { Kilometers = 582000, Miles = 224711.4 },
            Coordinates = new() { Lat = -22, Lng = 24 },
            CallingCodes = ["267"],
            Tlds = [".bw"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Motswana", M = "Motswana" },
                ["fra"] = new() { F = "Botswanaise", M = "Botswanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Bouvet Island",
                Official = "Bouvet Island",
                Alternates = ["Bouvetøya", "Bouvet-øya"],
                Native = new()
                {
                    ["nor"] = new() { Common = "Bouvetøya", Official = "Bouvetøya" },
                },
            },
            Codes = new() { Alpha2 = "BV", Alpha3 = "BVT", Ccn3 = "074", Cioc = "" },
            Capitals = [],
            Flag = new()
            {
                Emoji = "🇧🇻",
                UrlPng = "https://flags.restcountries.com/v5/w640/bv.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bv.svg",
            },
            Region = "Antarctic",
            Subregion = "",
            Population = 0,
            Languages = [new() { Iso6393 = "nor", Name = "Norwegian" }],
            Currencies = [],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 49, Miles = 18.9 },
            Coordinates = new() { Lat = -54.43333333, Lng = 3.4 },
            CallingCodes = ["47"],
            Tlds = [".bv"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "", M = "" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Brazil",
                Official = "Federative Republic of Brazil",
                Alternates = ["Brasil", "República Federativa do Brasil"],
                Native = new()
                {
                    ["por"] = new() { Common = "Brasil", Official = "República Federativa do Brasil" },
                },
            },
            Codes = new() { Alpha2 = "BR", Alpha3 = "BRA", Ccn3 = "076", Cioc = "BRA" },
            Capitals = [new() { Name = "Brasília" }],
            Flag = new()
            {
                Emoji = "🇧🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/br.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/br.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 212812405,
            Languages = [new() { Iso6393 = "por", Name = "Portuguese" }],
            Currencies = [new() { Code = "BRL", Name = "Brazilian real", Symbol = "R$" }],
            Borders = ["ARG", "BOL", "COL", "GUF", "GUY", "PRY", "PER", "SUR", "URY", "VEN"],
            Landlocked = false,
            Area = new() { Kilometers = 8515767, Miles = 3287954.7 },
            Coordinates = new() { Lat = -10, Lng = -55 },
            CallingCodes = ["55"],
            Tlds = [".br"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Brazilian", M = "Brazilian" },
                ["fra"] = new() { F = "Brésilienne", M = "Brésilien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "British Indian Ocean Territory",
                Official = "British Indian Ocean Territory",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "British Indian Ocean Territory", Official = "British Indian Ocean Territory" },
                },
            },
            Codes = new() { Alpha2 = "IO", Alpha3 = "IOT", Ccn3 = "086", Cioc = "" },
            Capitals = [new() { Name = "Diego Garcia" }],
            Flag = new()
            {
                Emoji = "🇮🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/io.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/io.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 3000,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 60, Miles = 23.2 },
            Coordinates = new() { Lat = -6, Lng = 71.5 },
            CallingCodes = ["246"],
            Tlds = [".io"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Indian", M = "Indian" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "British Virgin Islands",
                Official = "Virgin Islands",
                Alternates = ["Virgin Islands, British"],
                Native = new()
                {
                    ["eng"] = new() { Common = "British Virgin Islands", Official = "Virgin Islands" },
                },
            },
            Codes = new() { Alpha2 = "VG", Alpha3 = "VGB", Ccn3 = "092", Cioc = "IVB" },
            Capitals = [new() { Name = "Road Town" }],
            Flag = new()
            {
                Emoji = "🇻🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/vg.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/vg.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 39732,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 151, Miles = 58.3 },
            Coordinates = new() { Lat = 18.431383, Lng = -64.62305 },
            CallingCodes = ["1284"],
            Tlds = [".vg"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Virgin Islander", M = "Virgin Islander" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Brunei",
                Official = "Nation of Brunei, Abode of Peace",
                Alternates = ["Brunei Darussalam", "Nation of Brunei", "the Abode of Peace"],
                Native = new()
                {
                    ["msa"] = new() { Common = "Negara Brunei Darussalam", Official = "Nation of Brunei, Abode Damai" },
                },
            },
            Codes = new() { Alpha2 = "BN", Alpha3 = "BRN", Ccn3 = "096", Cioc = "BRU" },
            Capitals = [new() { Name = "Bandar Seri Begawan" }],
            Flag = new()
            {
                Emoji = "🇧🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/bn.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bn.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 466330,
            Languages = [new() { Iso6393 = "msa", Name = "Malay" }],
            Currencies = [new() { Code = "BND", Name = "Brunei dollar", Symbol = "$" }, new() { Code = "SGD", Name = "Singapore dollar", Symbol = "$" }],
            Borders = ["MYS"],
            Landlocked = false,
            Area = new() { Kilometers = 5765, Miles = 2225.9 },
            Coordinates = new() { Lat = 4.5, Lng = 114.66666666 },
            CallingCodes = ["673"],
            Tlds = [".bn"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Bruneian", M = "Bruneian" },
                ["fra"] = new() { F = "Brunéienne", M = "Brunéien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Bulgaria",
                Official = "Republic of Bulgaria",
                Alternates = ["Република България"],
                Native = new()
                {
                    ["bul"] = new() { Common = "България", Official = "Република България" },
                },
            },
            Codes = new() { Alpha2 = "BG", Alpha3 = "BGR", Ccn3 = "100", Cioc = "BUL" },
            Capitals = [new() { Name = "Sofia" }],
            Flag = new()
            {
                Emoji = "🇧🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/bg.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bg.svg",
            },
            Region = "Europe",
            Subregion = "Southeast Europe",
            Population = 6433302,
            Languages = [new() { Iso6393 = "bul", Name = "Bulgarian" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["GRC", "MKD", "ROU", "SRB", "TUR"],
            Landlocked = false,
            Area = new() { Kilometers = 110879, Miles = 42810.6 },
            Coordinates = new() { Lat = 43, Lng = 25 },
            CallingCodes = ["359"],
            Tlds = [".bg"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Bulgarian", M = "Bulgarian" },
                ["fra"] = new() { F = "Bulgare", M = "Bulgare" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Burkina Faso",
                Official = "Burkina Faso",
                Alternates = [],
                Native = new()
                {
                    ["fra"] = new() { Common = "Burkina Faso", Official = "République du Burkina" },
                },
            },
            Codes = new() { Alpha2 = "BF", Alpha3 = "BFA", Ccn3 = "854", Cioc = "BUR" },
            Capitals = [new() { Name = "Ouagadougou" }],
            Flag = new()
            {
                Emoji = "🇧🇫",
                UrlPng = "https://flags.restcountries.com/v5/w640/bf.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bf.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 24074580,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XOF", Name = "West African CFA franc", Symbol = "Fr" }],
            Borders = ["BEN", "CIV", "GHA", "MLI", "NER", "TGO"],
            Landlocked = true,
            Area = new() { Kilometers = 272967, Miles = 105393.1 },
            Coordinates = new() { Lat = 13, Lng = -2 },
            CallingCodes = ["226"],
            Tlds = [".bf"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Burkinabe", M = "Burkinabe" },
                ["fra"] = new() { F = "Burkinabée", M = "Burkinabé" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Burundi",
                Official = "Republic of Burundi",
                Alternates = ["Republika y'Uburundi", "République du Burundi"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Burundi", Official = "République du Burundi" },
                    ["run"] = new() { Common = "Uburundi", Official = "Republika y'Uburundi " },
                },
            },
            Codes = new() { Alpha2 = "BI", Alpha3 = "BDI", Ccn3 = "108", Cioc = "BDI" },
            Capitals = [new() { Name = "Gitega" }],
            Flag = new()
            {
                Emoji = "🇧🇮",
                UrlPng = "https://flags.restcountries.com/v5/w640/bi.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bi.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 14390003,
            Languages = [new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "run", Name = "Kirundi" }],
            Currencies = [new() { Code = "BIF", Name = "Burundian franc", Symbol = "Fr" }],
            Borders = ["COD", "RWA", "TZA"],
            Landlocked = true,
            Area = new() { Kilometers = 27834, Miles = 10746.8 },
            Coordinates = new() { Lat = -3.5, Lng = 30 },
            CallingCodes = ["257"],
            Tlds = [".bi"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Burundian", M = "Burundian" },
                ["fra"] = new() { F = "Burundaise", M = "Burundais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Cambodia",
                Official = "Kingdom of Cambodia",
                Alternates = [],
                Native = new()
                {
                    ["khm"] = new() { Common = "Kâmpŭchéa", Official = "ព្រះរាជាណាចក្រកម្ពុជា" },
                },
            },
            Codes = new() { Alpha2 = "KH", Alpha3 = "KHM", Ccn3 = "116", Cioc = "CAM" },
            Capitals = [new() { Name = "Phnom Penh" }],
            Flag = new()
            {
                Emoji = "🇰🇭",
                UrlPng = "https://flags.restcountries.com/v5/w640/kh.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/kh.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 17847982,
            Languages = [new() { Iso6393 = "khm", Name = "Khmer" }],
            Currencies = [new() { Code = "KHR", Name = "Cambodian riel", Symbol = "៛" }, new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = ["LAO", "THA", "VNM"],
            Landlocked = false,
            Area = new() { Kilometers = 181035, Miles = 69898 },
            Coordinates = new() { Lat = 13, Lng = 105 },
            CallingCodes = ["855"],
            Tlds = [".kh"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Cambodian", M = "Cambodian" },
                ["fra"] = new() { F = "Cambodgienne", M = "Cambodgien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Cameroon",
                Official = "Republic of Cameroon",
                Alternates = ["République du Cameroun"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Cameroon", Official = "Republic of Cameroon" },
                    ["fra"] = new() { Common = "Cameroun", Official = "République du Cameroun" },
                },
            },
            Codes = new() { Alpha2 = "CM", Alpha3 = "CMR", Ccn3 = "120", Cioc = "CMR" },
            Capitals = [new() { Name = "Yaoundé" }],
            Flag = new()
            {
                Emoji = "🇨🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/cm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cm.svg",
            },
            Region = "Africa",
            Subregion = "Middle Africa",
            Population = 29879337,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XAF", Name = "Central African CFA franc", Symbol = "Fr" }],
            Borders = ["CAF", "TCD", "COG", "GNQ", "GAB", "NGA"],
            Landlocked = false,
            Area = new() { Kilometers = 475442, Miles = 183569.1 },
            Coordinates = new() { Lat = 6, Lng = 12 },
            CallingCodes = ["237"],
            Tlds = [".cm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Cameroonian", M = "Cameroonian" },
                ["fra"] = new() { F = "Camerounaise", M = "Camerounais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Canada",
                Official = "Canada",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Canada", Official = "Canada" },
                    ["fra"] = new() { Common = "Canada", Official = "Canada" },
                },
            },
            Codes = new() { Alpha2 = "CA", Alpha3 = "CAN", Ccn3 = "124", Cioc = "CAN" },
            Capitals = [new() { Name = "Ottawa" }],
            Flag = new()
            {
                Emoji = "🇨🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/ca.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ca.svg",
            },
            Region = "Americas",
            Subregion = "North America",
            Population = 41651653,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "CAD", Name = "Canadian dollar", Symbol = "$" }],
            Borders = ["USA"],
            Landlocked = false,
            Area = new() { Kilometers = 9984670, Miles = 3855101.1 },
            Coordinates = new() { Lat = 60, Lng = -95 },
            CallingCodes = ["1"],
            Tlds = [".ca"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Canadian", M = "Canadian" },
                ["fra"] = new() { F = "Canadienne", M = "Canadien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Cape Verde",
                Official = "Republic of Cabo Verde",
                Alternates = ["República de Cabo Verde"],
                Native = new()
                {
                    ["por"] = new() { Common = "Cabo Verde", Official = "República de Cabo Verde" },
                },
            },
            Codes = new() { Alpha2 = "CV", Alpha3 = "CPV", Ccn3 = "132", Cioc = "CPV" },
            Capitals = [new() { Name = "Praia" }],
            Flag = new()
            {
                Emoji = "🇨🇻",
                UrlPng = "https://flags.restcountries.com/v5/w640/cv.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cv.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 527326,
            Languages = [new() { Iso6393 = "por", Name = "Portuguese" }],
            Currencies = [new() { Code = "CVE", Name = "Cape Verdean escudo", Symbol = "Esc" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 4033, Miles = 1557.1 },
            Coordinates = new() { Lat = 16, Lng = -24 },
            CallingCodes = ["238"],
            Tlds = [".cv"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Cape Verdian", M = "Cape Verdian" },
                ["fra"] = new() { F = "Cap-verdienne", M = "Cap-verdien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Caribbean Netherlands",
                Official = "Bonaire, Sint Eustatius and Saba",
                Alternates = ["BES islands", "Bonaire Sint Eustatius and Saba"],
                Native = new()
                {
                    ["nld"] = new() { Common = "Caribisch Nederland", Official = "Bonaire, Sint Eustatius en Saba" },
                    ["pap"] = new() { Common = "Boneiru, Sint Eustatius y Saba", Official = "Boneiru, Sint Eustatius y Saba" },
                },
            },
            Codes = new() { Alpha2 = "BQ", Alpha3 = "BES", Ccn3 = "535", Cioc = "" },
            Capitals = [new() { Name = "Kralendijk" }, new() { Name = "Oranjestad" }, new() { Name = "The Bottom" }],
            Flag = new()
            {
                Emoji = "",
                UrlPng = "https://flags.restcountries.com/v5/w640/bq.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bq.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 29000,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "nld", Name = "Dutch" }, new() { Iso6393 = "pap", Name = "Papiamento" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 328, Miles = 126.6 },
            Coordinates = new() { Lat = 12.18, Lng = -68.25 },
            CallingCodes = ["599"],
            Tlds = [".bq", ".nl"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Dutch", M = "Dutch" },
                ["fra"] = new() { F = "Néerlandaise", M = "Néerlandais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Cayman Islands",
                Official = "Cayman Islands",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Cayman Islands", Official = "Cayman Islands" },
                },
            },
            Codes = new() { Alpha2 = "KY", Alpha3 = "CYM", Ccn3 = "136", Cioc = "CAY" },
            Capitals = [new() { Name = "George Town" }],
            Flag = new()
            {
                Emoji = "🇰🇾",
                UrlPng = "https://flags.restcountries.com/v5/w640/ky.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ky.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 75844,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "KYD", Name = "Cayman Islands dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 264, Miles = 101.9 },
            Coordinates = new() { Lat = 19.5, Lng = -80.5 },
            CallingCodes = ["1345"],
            Tlds = [".ky"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Caymanian", M = "Caymanian" },
                ["fra"] = new() { F = "Caïmanienne", M = "Caïmanien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Central African Republic",
                Official = "Central African Republic",
                Alternates = ["République centrafricaine"],
                Native = new()
                {
                    ["fra"] = new() { Common = "République centrafricaine", Official = "République centrafricaine" },
                    ["sag"] = new() { Common = "Bêafrîka", Official = "Ködörösêse tî Bêafrîka" },
                },
            },
            Codes = new() { Alpha2 = "CF", Alpha3 = "CAF", Ccn3 = "140", Cioc = "CAF" },
            Capitals = [new() { Name = "Bangui" }],
            Flag = new()
            {
                Emoji = "🇨🇫",
                UrlPng = "https://flags.restcountries.com/v5/w640/cf.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cf.svg",
            },
            Region = "Africa",
            Subregion = "Middle Africa",
            Population = 5513282,
            Languages = [new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "sag", Name = "Sango" }],
            Currencies = [new() { Code = "XAF", Name = "Central African CFA franc", Symbol = "Fr" }],
            Borders = ["CMR", "TCD", "COD", "COG", "SSD", "SDN"],
            Landlocked = true,
            Area = new() { Kilometers = 622984, Miles = 240535.4 },
            Coordinates = new() { Lat = 7, Lng = 21 },
            CallingCodes = ["236"],
            Tlds = [".cf"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Central African", M = "Central African" },
                ["fra"] = new() { F = "Centrafricaine", M = "Centrafricain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Chad",
                Official = "Republic of Chad",
                Alternates = ["Tchad", "République du Tchad"],
                Native = new()
                {
                    ["ara"] = new() { Common = "تشاد", Official = "جمهورية تشاد" },
                    ["fra"] = new() { Common = "Tchad", Official = "République du Tchad" },
                },
            },
            Codes = new() { Alpha2 = "TD", Alpha3 = "TCD", Ccn3 = "148", Cioc = "CHA" },
            Capitals = [new() { Name = "N'Djamena" }],
            Flag = new()
            {
                Emoji = "🇹🇩",
                UrlPng = "https://flags.restcountries.com/v5/w640/td.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/td.svg",
            },
            Region = "Africa",
            Subregion = "Middle Africa",
            Population = 21003705,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }, new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XAF", Name = "Central African CFA franc", Symbol = "Fr" }],
            Borders = ["CMR", "CAF", "LBY", "NER", "NGA", "SDN"],
            Landlocked = true,
            Area = new() { Kilometers = 1284000, Miles = 495755 },
            Coordinates = new() { Lat = 15, Lng = 19 },
            CallingCodes = ["235"],
            Tlds = [".td"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Chadian", M = "Chadian" },
                ["fra"] = new() { F = "Tchadienne", M = "Tchadien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Chile",
                Official = "Republic of Chile",
                Alternates = ["República de Chile"],
                Native = new()
                {
                    ["spa"] = new() { Common = "Chile", Official = "República de Chile" },
                },
            },
            Codes = new() { Alpha2 = "CL", Alpha3 = "CHL", Ccn3 = "152", Cioc = "CHI" },
            Capitals = [new() { Name = "Santiago" }],
            Flag = new()
            {
                Emoji = "🇨🇱",
                UrlPng = "https://flags.restcountries.com/v5/w640/cl.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cl.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 19859921,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "CLP", Name = "Chilean peso", Symbol = "$" }],
            Borders = ["ARG", "BOL", "PER"],
            Landlocked = false,
            Area = new() { Kilometers = 756102, Miles = 291932.5 },
            Coordinates = new() { Lat = -30, Lng = -71 },
            CallingCodes = ["56"],
            Tlds = [".cl"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Chilean", M = "Chilean" },
                ["fra"] = new() { F = "Chilienne", M = "Chilien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "China",
                Official = "People's Republic of China",
                Alternates = ["Zhōngguó", "Zhongguo", "Zhonghua", "中华人民共和国", "Zhōnghuá Rénmín Gònghéguó"],
                Native = new()
                {
                    ["zho"] = new() { Common = "中国", Official = "中华人民共和国" },
                },
            },
            Codes = new() { Alpha2 = "CN", Alpha3 = "CHN", Ccn3 = "156", Cioc = "CHN" },
            Capitals = [new() { Name = "Beijing" }],
            Flag = new()
            {
                Emoji = "🇨🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/cn.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cn.svg",
            },
            Region = "Asia",
            Subregion = "Eastern Asia",
            Population = 1406585000,
            Languages = [new() { Iso6393 = "zho", Name = "Chinese" }],
            Currencies = [new() { Code = "CNY", Name = "Chinese yuan", Symbol = "¥" }],
            Borders = ["AFG", "BTN", "MMR", "HKG", "IND", "KAZ", "NPL", "PRK", "KGZ", "LAO", "MAC", "MNG", "PAK", "RUS", "TJK", "VNM"],
            Landlocked = false,
            Area = new() { Kilometers = 9706961, Miles = 3747877.1 },
            Coordinates = new() { Lat = 35, Lng = 105 },
            CallingCodes = ["86"],
            Tlds = [".cn", ".中国", ".中國", ".公司", ".网络"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Chinese", M = "Chinese" },
                ["fra"] = new() { F = "Chinoise", M = "Chinois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Christmas Island",
                Official = "Territory of Christmas Island",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Christmas Island", Official = "Territory of Christmas Island" },
                },
            },
            Codes = new() { Alpha2 = "CX", Alpha3 = "CXR", Ccn3 = "162", Cioc = "" },
            Capitals = [new() { Name = "Flying Fish Cove" }],
            Flag = new()
            {
                Emoji = "🇨🇽",
                UrlPng = "https://flags.restcountries.com/v5/w640/cx.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cx.svg",
            },
            Region = "Oceania",
            Subregion = "Australia and New Zealand",
            Population = 1692,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "AUD", Name = "Australian dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 135, Miles = 52.1 },
            Coordinates = new() { Lat = -10.5, Lng = 105.66666666 },
            CallingCodes = ["61"],
            Tlds = [".cx"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Christmas Islander", M = "Christmas Islander" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Cocos (Keeling) Islands",
                Official = "Territory of the Cocos (Keeling) Islands",
                Alternates = ["Keeling Islands", "Cocos Islands"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Cocos (Keeling) Islands", Official = "Territory of the Cocos (Keeling) Islands" },
                },
            },
            Codes = new() { Alpha2 = "CC", Alpha3 = "CCK", Ccn3 = "166", Cioc = "" },
            Capitals = [new() { Name = "West Island" }],
            Flag = new()
            {
                Emoji = "🇨🇨",
                UrlPng = "https://flags.restcountries.com/v5/w640/cc.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cc.svg",
            },
            Region = "Oceania",
            Subregion = "Australia and New Zealand",
            Population = 593,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "AUD", Name = "Australian dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 14, Miles = 5.4 },
            Coordinates = new() { Lat = -12.5, Lng = 96.83333333 },
            CallingCodes = ["61"],
            Tlds = [".cc"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Cocos Islander", M = "Cocos Islander" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Colombia",
                Official = "Republic of Colombia",
                Alternates = ["República de Colombia"],
                Native = new()
                {
                    ["spa"] = new() { Common = "Colombia", Official = "República de Colombia" },
                },
            },
            Codes = new() { Alpha2 = "CO", Alpha3 = "COL", Ccn3 = "170", Cioc = "COL" },
            Capitals = [new() { Name = "Bogotá" }],
            Flag = new()
            {
                Emoji = "🇨🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/co.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/co.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 53425635,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "COP", Name = "Colombian peso", Symbol = "$" }],
            Borders = ["BRA", "ECU", "PAN", "PER", "VEN"],
            Landlocked = false,
            Area = new() { Kilometers = 1141748, Miles = 440831.2 },
            Coordinates = new() { Lat = 4, Lng = -72 },
            CallingCodes = ["57"],
            Tlds = [".co"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Colombian", M = "Colombian" },
                ["fra"] = new() { F = "Colombienne", M = "Colombien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Comoros",
                Official = "Union of the Comoros",
                Alternates = ["Union des Comores", "Udzima wa Komori", "al-Ittiḥād al-Qumurī"],
                Native = new()
                {
                    ["ara"] = new() { Common = "جزر القمر", Official = "الاتحاد القمري" },
                    ["fra"] = new() { Common = "Comores", Official = "Union des Comores" },
                    ["zdj"] = new() { Common = "Komori", Official = "Udzima wa Komori" },
                },
            },
            Codes = new() { Alpha2 = "KM", Alpha3 = "COM", Ccn3 = "174", Cioc = "COM" },
            Capitals = [new() { Name = "Moroni" }],
            Flag = new()
            {
                Emoji = "🇰🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/km.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/km.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 882847,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }, new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "zdj", Name = "Comorian" }],
            Currencies = [new() { Code = "KMF", Name = "Comorian franc", Symbol = "Fr" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 1862, Miles = 718.9 },
            Coordinates = new() { Lat = -12.16666666, Lng = 44.25 },
            CallingCodes = ["269"],
            Tlds = [".km"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Comoran", M = "Comoran" },
                ["fra"] = new() { F = "Comorienne", M = "Comorien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Congo",
                Official = "Republic of the Congo",
                Alternates = ["Congo-Brazzaville"],
                Native = new()
                {
                    ["fra"] = new() { Common = "République du Congo", Official = "République du Congo" },
                    ["kon"] = new() { Common = "Repubilika ya Kongo", Official = "Repubilika ya Kongo" },
                    ["lin"] = new() { Common = "Republíki ya Kongó", Official = "Republíki ya Kongó" },
                },
            },
            Codes = new() { Alpha2 = "CG", Alpha3 = "COG", Ccn3 = "178", Cioc = "CGO" },
            Capitals = [new() { Name = "Brazzaville" }],
            Flag = new()
            {
                Emoji = "🇨🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/cg.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cg.svg",
            },
            Region = "Africa",
            Subregion = "Middle Africa",
            Population = 6484437,
            Languages = [new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "kon", Name = "Kikongo" }, new() { Iso6393 = "lin", Name = "Lingala" }],
            Currencies = [new() { Code = "XAF", Name = "Central African CFA franc", Symbol = "Fr" }],
            Borders = ["AGO", "CMR", "CAF", "COD", "GAB"],
            Landlocked = false,
            Area = new() { Kilometers = 342000, Miles = 132046.9 },
            Coordinates = new() { Lat = -1, Lng = 15 },
            CallingCodes = ["242"],
            Tlds = [".cg"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Congolese", M = "Congolese" },
                ["fra"] = new() { F = "Congolaise", M = "Congolais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Cook Islands",
                Official = "Cook Islands",
                Alternates = ["Kūki 'Āirani"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Cook Islands", Official = "Cook Islands" },
                    ["rar"] = new() { Common = "Kūki 'Āirani", Official = "Kūki 'Āirani" },
                },
            },
            Codes = new() { Alpha2 = "CK", Alpha3 = "COK", Ccn3 = "184", Cioc = "COK" },
            Capitals = [new() { Name = "Avarua" }],
            Flag = new()
            {
                Emoji = "🇨🇰",
                UrlPng = "https://flags.restcountries.com/v5/w640/ck.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ck.svg",
            },
            Region = "Oceania",
            Subregion = "Polynesia",
            Population = 15040,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "rar", Name = "Cook Islands Māori" }],
            Currencies = [new() { Code = "CKD", Name = "Cook Islands dollar", Symbol = "$" }, new() { Code = "NZD", Name = "New Zealand dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 236, Miles = 91.1 },
            Coordinates = new() { Lat = -21.23333333, Lng = -159.76666666 },
            CallingCodes = ["682"],
            Tlds = [".ck"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Cook Islander", M = "Cook Islander" },
                ["fra"] = new() { F = "Cookienne", M = "Cookien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Costa Rica",
                Official = "Republic of Costa Rica",
                Alternates = ["República de Costa Rica"],
                Native = new()
                {
                    ["spa"] = new() { Common = "Costa Rica", Official = "República de Costa Rica" },
                },
            },
            Codes = new() { Alpha2 = "CR", Alpha3 = "CRI", Ccn3 = "188", Cioc = "CRC" },
            Capitals = [new() { Name = "San José" }],
            Flag = new()
            {
                Emoji = "🇨🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/cr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cr.svg",
            },
            Region = "Americas",
            Subregion = "Central America",
            Population = 5152950,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "CRC", Name = "Costa Rican colón", Symbol = "₡" }],
            Borders = ["NIC", "PAN"],
            Landlocked = false,
            Area = new() { Kilometers = 51100, Miles = 19729.8 },
            Coordinates = new() { Lat = 10, Lng = -84 },
            CallingCodes = ["506"],
            Tlds = [".cr"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Costa Rican", M = "Costa Rican" },
                ["fra"] = new() { F = "Costaricaine", M = "Costaricain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Croatia",
                Official = "Republic of Croatia",
                Alternates = ["Hrvatska", "Republika Hrvatska"],
                Native = new()
                {
                    ["hrv"] = new() { Common = "Hrvatska", Official = "Republika Hrvatska" },
                },
            },
            Codes = new() { Alpha2 = "HR", Alpha3 = "HRV", Ccn3 = "191", Cioc = "CRO" },
            Capitals = [new() { Name = "Zagreb" }],
            Flag = new()
            {
                Emoji = "🇭🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/hr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/hr.svg",
            },
            Region = "Europe",
            Subregion = "Southeast Europe",
            Population = 3876200,
            Languages = [new() { Iso6393 = "hrv", Name = "Croatian" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["BIH", "HUN", "MNE", "SRB", "SVN"],
            Landlocked = false,
            Area = new() { Kilometers = 56594, Miles = 21851.1 },
            Coordinates = new() { Lat = 45.16666666, Lng = 15.5 },
            CallingCodes = ["385"],
            Tlds = [".hr"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Croatian", M = "Croatian" },
                ["fra"] = new() { F = "Croate", M = "Croate" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Cuba",
                Official = "Republic of Cuba",
                Alternates = ["República de Cuba"],
                Native = new()
                {
                    ["spa"] = new() { Common = "Cuba", Official = "República de Cuba" },
                },
            },
            Codes = new() { Alpha2 = "CU", Alpha3 = "CUB", Ccn3 = "192", Cioc = "CUB" },
            Capitals = [new() { Name = "Havana" }],
            Flag = new()
            {
                Emoji = "🇨🇺",
                UrlPng = "https://flags.restcountries.com/v5/w640/cu.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cu.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 10937203,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "CUC", Name = "Cuban convertible peso", Symbol = "$" }, new() { Code = "CUP", Name = "Cuban peso", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 109884, Miles = 42426.4 },
            Coordinates = new() { Lat = 21.5, Lng = -80 },
            CallingCodes = ["53"],
            Tlds = [".cu"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Cuban", M = "Cuban" },
                ["fra"] = new() { F = "Cubaine", M = "Cubain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Curaçao",
                Official = "Country of Curaçao",
                Alternates = ["Curacao", "Kòrsou", "Land Curaçao", "Pais Kòrsou"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Curaçao", Official = "Country of Curaçao" },
                    ["nld"] = new() { Common = "Curaçao", Official = "Land Curaçao" },
                    ["pap"] = new() { Common = "Pais Kòrsou", Official = "Pais Kòrsou" },
                },
            },
            Codes = new() { Alpha2 = "CW", Alpha3 = "CUW", Ccn3 = "531", Cioc = "" },
            Capitals = [new() { Name = "Willemstad" }],
            Flag = new()
            {
                Emoji = "🇨🇼",
                UrlPng = "https://flags.restcountries.com/v5/w640/cw.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cw.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 156263,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "nld", Name = "Dutch" }, new() { Iso6393 = "pap", Name = "Papiamento" }],
            Currencies = [new() { Code = "ANG", Name = "Netherlands Antillean guilder", Symbol = "ƒ" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 444, Miles = 171.4 },
            Coordinates = new() { Lat = 12.116667, Lng = -68.933333 },
            CallingCodes = ["599"],
            Tlds = [".cw"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Curaçaoan", M = "Curaçaoan" },
                ["fra"] = new() { F = "Curacienne", M = "Curacien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Cyprus",
                Official = "Republic of Cyprus",
                Alternates = ["Kýpros", "Kıbrıs", "Κυπριακή Δημοκρατία", "Kıbrıs Cumhuriyeti"],
                Native = new()
                {
                    ["ell"] = new() { Common = "Κύπρος", Official = "Δημοκρατία της Κύπρος" },
                    ["tur"] = new() { Common = "Kıbrıs", Official = "Kıbrıs Cumhuriyeti" },
                },
            },
            Codes = new() { Alpha2 = "CY", Alpha3 = "CYP", Ccn3 = "196", Cioc = "CYP" },
            Capitals = [new() { Name = "Nicosia" }],
            Flag = new()
            {
                Emoji = "🇨🇾",
                UrlPng = "https://flags.restcountries.com/v5/w640/cy.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cy.svg",
            },
            Region = "Europe",
            Subregion = "Southern Europe",
            Population = 1370754,
            Languages = [new() { Iso6393 = "ell", Name = "Greek" }, new() { Iso6393 = "tur", Name = "Turkish" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 9251, Miles = 3571.8 },
            Coordinates = new() { Lat = 35, Lng = 33 },
            CallingCodes = ["357"],
            Tlds = [".cy"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Cypriot", M = "Cypriot" },
                ["fra"] = new() { F = "Chypriote", M = "Chypriote" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Czechia",
                Official = "Czech Republic",
                Alternates = ["Česká republika", "Česko"],
                Native = new()
                {
                    ["ces"] = new() { Common = "Česko", Official = "Česká republika" },
                    ["slk"] = new() { Common = "Česko", Official = "Česká republika" },
                },
            },
            Codes = new() { Alpha2 = "CZ", Alpha3 = "CZE", Ccn3 = "203", Cioc = "CZE" },
            Capitals = [new() { Name = "Prague" }],
            Flag = new()
            {
                Emoji = "🇨🇿",
                UrlPng = "https://flags.restcountries.com/v5/w640/cz.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cz.svg",
            },
            Region = "Europe",
            Subregion = "Central Europe",
            Population = 10886878,
            Languages = [new() { Iso6393 = "ces", Name = "Czech" }, new() { Iso6393 = "slk", Name = "Slovak" }],
            Currencies = [new() { Code = "CZK", Name = "Czech koruna", Symbol = "Kč" }],
            Borders = ["AUT", "DEU", "POL", "SVK"],
            Landlocked = true,
            Area = new() { Kilometers = 78865, Miles = 30449.9 },
            Coordinates = new() { Lat = 49.75, Lng = 15.5 },
            CallingCodes = ["420"],
            Tlds = [".cz"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Czech", M = "Czech" },
                ["fra"] = new() { F = "Tchèque", M = "Tchèque" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "DR Congo",
                Official = "Democratic Republic of the Congo",
                Alternates = ["Congo-Kinshasa", "Congo, the Democratic Republic of the", "Democratic Republic of Congo", "DRC"],
                Native = new()
                {
                    ["fra"] = new() { Common = "RD Congo", Official = "République démocratique du Congo" },
                    ["kon"] = new() { Common = "Repubilika ya Kongo Demokratiki", Official = "Repubilika ya Kongo Demokratiki" },
                    ["lin"] = new() { Common = "Republiki ya Kongó Demokratiki", Official = "Republiki ya Kongó Demokratiki" },
                    ["lua"] = new() { Common = "Ditunga dia Kongu wa Mungalaata", Official = "Ditunga dia Kongu wa Mungalaata" },
                    ["swa"] = new() { Common = "Jamhuri ya Kidemokrasia ya Kongo", Official = "Jamhuri ya Kidemokrasia ya Kongo" },
                },
            },
            Codes = new() { Alpha2 = "CD", Alpha3 = "COD", Ccn3 = "180", Cioc = "COD" },
            Capitals = [new() { Name = "Kinshasa" }],
            Flag = new()
            {
                Emoji = "🇨🇩",
                UrlPng = "https://flags.restcountries.com/v5/w640/cd.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/cd.svg",
            },
            Region = "Africa",
            Subregion = "Middle Africa",
            Population = 112832473,
            Languages = [new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "kon", Name = "Kikongo" }, new() { Iso6393 = "lin", Name = "Lingala" }, new() { Iso6393 = "lua", Name = "Tshiluba" }, new() { Iso6393 = "swa", Name = "Swahili" }],
            Currencies = [new() { Code = "CDF", Name = "Congolese franc", Symbol = "FC" }],
            Borders = ["AGO", "BDI", "CAF", "COG", "RWA", "SSD", "TZA", "UGA", "ZMB"],
            Landlocked = false,
            Area = new() { Kilometers = 2344858, Miles = 905354.4 },
            Coordinates = new() { Lat = 0, Lng = 25 },
            CallingCodes = ["243"],
            Tlds = [".cd"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Congolese", M = "Congolese" },
                ["fra"] = new() { F = "Congolaise", M = "Congolais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Denmark",
                Official = "Kingdom of Denmark",
                Alternates = ["Danmark", "Kongeriget Danmark"],
                Native = new()
                {
                    ["dan"] = new() { Common = "Danmark", Official = "Kongeriget Danmark" },
                },
            },
            Codes = new() { Alpha2 = "DK", Alpha3 = "DNK", Ccn3 = "208", Cioc = "DEN" },
            Capitals = [new() { Name = "Copenhagen" }],
            Flag = new()
            {
                Emoji = "🇩🇰",
                UrlPng = "https://flags.restcountries.com/v5/w640/dk.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/dk.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 6009169,
            Languages = [new() { Iso6393 = "dan", Name = "Danish" }],
            Currencies = [new() { Code = "DKK", Name = "Danish krone", Symbol = "kr" }],
            Borders = ["DEU"],
            Landlocked = false,
            Area = new() { Kilometers = 43094, Miles = 16638.7 },
            Coordinates = new() { Lat = 56, Lng = 10 },
            CallingCodes = ["45"],
            Tlds = [".dk"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Danish", M = "Danish" },
                ["fra"] = new() { F = "Danoise", M = "Danois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Djibouti",
                Official = "Republic of Djibouti",
                Alternates = ["Jabuuti", "Gabuuti", "République de Djibouti", "Gabuutih Ummuuno", "Jamhuuriyadda Jabuuti"],
                Native = new()
                {
                    ["ara"] = new() { Common = "جيبوتي", Official = "جمهورية جيبوتي" },
                    ["fra"] = new() { Common = "Djibouti", Official = "République de Djibouti" },
                },
            },
            Codes = new() { Alpha2 = "DJ", Alpha3 = "DJI", Ccn3 = "262", Cioc = "DJI" },
            Capitals = [new() { Name = "Djibouti" }],
            Flag = new()
            {
                Emoji = "🇩🇯",
                UrlPng = "https://flags.restcountries.com/v5/w640/dj.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/dj.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 1184076,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }, new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "DJF", Name = "Djiboutian franc", Symbol = "Fr" }],
            Borders = ["ERI", "ETH", "SOM"],
            Landlocked = false,
            Area = new() { Kilometers = 23200, Miles = 8957.6 },
            Coordinates = new() { Lat = 11.5, Lng = 43 },
            CallingCodes = ["253"],
            Tlds = [".dj"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Djibouti", M = "Djibouti" },
                ["fra"] = new() { F = "Djiboutienne", M = "Djiboutien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Dominica",
                Official = "Commonwealth of Dominica",
                Alternates = ["Dominique", "Wai‘tu kubuli"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Dominica", Official = "Commonwealth of Dominica" },
                },
            },
            Codes = new() { Alpha2 = "DM", Alpha3 = "DMA", Ccn3 = "212", Cioc = "DMA" },
            Capitals = [new() { Name = "Roseau" }],
            Flag = new()
            {
                Emoji = "🇩🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/dm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/dm.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 65871,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "XCD", Name = "Eastern Caribbean dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 751, Miles = 290 },
            Coordinates = new() { Lat = 15.41666666, Lng = -61.33333333 },
            CallingCodes = ["1767"],
            Tlds = [".dm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Dominican", M = "Dominican" },
                ["fra"] = new() { F = "Dominiquaise", M = "Dominiquais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Dominican Republic",
                Official = "Dominican Republic",
                Alternates = [],
                Native = new()
                {
                    ["spa"] = new() { Common = "República Dominicana", Official = "República Dominicana" },
                },
            },
            Codes = new() { Alpha2 = "DO", Alpha3 = "DOM", Ccn3 = "214", Cioc = "DOM" },
            Capitals = [new() { Name = "Santo Domingo" }],
            Flag = new()
            {
                Emoji = "🇩🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/do.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/do.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 11520487,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "DOP", Name = "Dominican peso", Symbol = "$" }],
            Borders = ["HTI"],
            Landlocked = false,
            Area = new() { Kilometers = 48671, Miles = 18792 },
            Coordinates = new() { Lat = 19, Lng = -70.66666666 },
            CallingCodes = ["1809", "1829", "1849"],
            Tlds = [".do"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Dominican", M = "Dominican" },
                ["fra"] = new() { F = "Dominicaine", M = "Dominicain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Ecuador",
                Official = "Republic of Ecuador",
                Alternates = ["República del Ecuador"],
                Native = new()
                {
                    ["spa"] = new() { Common = "Ecuador", Official = "República del Ecuador" },
                },
            },
            Codes = new() { Alpha2 = "EC", Alpha3 = "ECU", Ccn3 = "218", Cioc = "ECU" },
            Capitals = [new() { Name = "Quito" }],
            Flag = new()
            {
                Emoji = "🇪🇨",
                UrlPng = "https://flags.restcountries.com/v5/w640/ec.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ec.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 18289896,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = ["COL", "PER"],
            Landlocked = false,
            Area = new() { Kilometers = 276841, Miles = 106888.9 },
            Coordinates = new() { Lat = -2, Lng = -77.5 },
            CallingCodes = ["593"],
            Tlds = [".ec"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Ecuadorean", M = "Ecuadorean" },
                ["fra"] = new() { F = "Équatorienne", M = "Équatorien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Egypt",
                Official = "Arab Republic of Egypt",
                Alternates = [],
                Native = new()
                {
                    ["ara"] = new() { Common = "مصر", Official = "جمهورية مصر العربية" },
                },
            },
            Codes = new() { Alpha2 = "EG", Alpha3 = "EGY", Ccn3 = "818", Cioc = "EGY" },
            Capitals = [new() { Name = "Cairo" }],
            Flag = new()
            {
                Emoji = "🇪🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/eg.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/eg.svg",
            },
            Region = "Africa",
            Subregion = "Northern Africa",
            Population = 118365995,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "EGP", Name = "Egyptian pound", Symbol = "£" }],
            Borders = ["ISR", "LBY", "PSE", "SDN"],
            Landlocked = false,
            Area = new() { Kilometers = 1002450, Miles = 387047.9 },
            Coordinates = new() { Lat = 27, Lng = 30 },
            CallingCodes = ["20"],
            Tlds = [".eg", ".مصر"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Egyptian", M = "Egyptian" },
                ["fra"] = new() { F = "Égyptienne", M = "Égyptien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "El Salvador",
                Official = "Republic of El Salvador",
                Alternates = ["República de El Salvador"],
                Native = new()
                {
                    ["spa"] = new() { Common = "El Salvador", Official = "República de El Salvador" },
                },
            },
            Codes = new() { Alpha2 = "SV", Alpha3 = "SLV", Ccn3 = "222", Cioc = "ESA" },
            Capitals = [new() { Name = "San Salvador" }],
            Flag = new()
            {
                Emoji = "🇸🇻",
                UrlPng = "https://flags.restcountries.com/v5/w640/sv.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sv.svg",
            },
            Region = "Americas",
            Subregion = "Central America",
            Population = 6365503,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = ["GTM", "HND"],
            Landlocked = false,
            Area = new() { Kilometers = 21041, Miles = 8124 },
            Coordinates = new() { Lat = 13.83333333, Lng = -88.91666666 },
            CallingCodes = ["503"],
            Tlds = [".sv"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Salvadoran", M = "Salvadoran" },
                ["fra"] = new() { F = "Salvadorienne", M = "Salvadorien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Equatorial Guinea",
                Official = "Republic of Equatorial Guinea",
                Alternates = ["República de Guinea Ecuatorial", "République de Guinée équatoriale", "República da Guiné Equatorial"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Guinée équatoriale", Official = "République de la Guinée Équatoriale" },
                    ["por"] = new() { Common = "Guiné Equatorial", Official = "República da Guiné Equatorial" },
                    ["spa"] = new() { Common = "Guinea Ecuatorial", Official = "República de Guinea Ecuatorial" },
                },
            },
            Codes = new() { Alpha2 = "GQ", Alpha3 = "GNQ", Ccn3 = "226", Cioc = "GEQ" },
            Capitals = [new() { Name = "Malabo" }],
            Flag = new()
            {
                Emoji = "🇬🇶",
                UrlPng = "https://flags.restcountries.com/v5/w640/gq.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gq.svg",
            },
            Region = "Africa",
            Subregion = "Middle Africa",
            Population = 1938431,
            Languages = [new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "por", Name = "Portuguese" }, new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "XAF", Name = "Central African CFA franc", Symbol = "Fr" }],
            Borders = ["CMR", "GAB"],
            Landlocked = false,
            Area = new() { Kilometers = 28051, Miles = 10830.5 },
            Coordinates = new() { Lat = 2, Lng = 10 },
            CallingCodes = ["240"],
            Tlds = [".gq"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Equatorial Guinean", M = "Equatorial Guinean" },
                ["fra"] = new() { F = "Équato-guinéenne", M = "Équato-guinéen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Eritrea",
                Official = "State of Eritrea",
                Alternates = ["ሃገረ ኤርትራ", "Dawlat Iritriyá", "ʾErtrā", "Iritriyā"],
                Native = new()
                {
                    ["ara"] = new() { Common = "إريتريا", Official = "دولة إريتريا" },
                    ["eng"] = new() { Common = "Eritrea", Official = "State of Eritrea" },
                    ["tir"] = new() { Common = "ኤርትራ", Official = "ሃገረ ኤርትራ" },
                },
            },
            Codes = new() { Alpha2 = "ER", Alpha3 = "ERI", Ccn3 = "232", Cioc = "ERI" },
            Capitals = [new() { Name = "Asmara" }],
            Flag = new()
            {
                Emoji = "🇪🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/er.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/er.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 3607003,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }, new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "tir", Name = "Tigrinya" }],
            Currencies = [new() { Code = "ERN", Name = "Eritrean nakfa", Symbol = "Nfk" }],
            Borders = ["DJI", "ETH", "SDN"],
            Landlocked = false,
            Area = new() { Kilometers = 117600, Miles = 45405.6 },
            Coordinates = new() { Lat = 15, Lng = 39 },
            CallingCodes = ["291"],
            Tlds = [".er"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Eritrean", M = "Eritrean" },
                ["fra"] = new() { F = "Érythréenne", M = "Érythréen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Estonia",
                Official = "Republic of Estonia",
                Alternates = ["Eesti", "Eesti Vabariik"],
                Native = new()
                {
                    ["est"] = new() { Common = "Eesti", Official = "Eesti Vabariik" },
                },
            },
            Codes = new() { Alpha2 = "EE", Alpha3 = "EST", Ccn3 = "233", Cioc = "EST" },
            Capitals = [new() { Name = "Tallinn" }],
            Flag = new()
            {
                Emoji = "🇪🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/ee.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ee.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 1366475,
            Languages = [new() { Iso6393 = "est", Name = "Estonian" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["LVA", "RUS"],
            Landlocked = false,
            Area = new() { Kilometers = 45227, Miles = 17462.2 },
            Coordinates = new() { Lat = 59, Lng = 26 },
            CallingCodes = ["372"],
            Tlds = [".ee"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Estonian", M = "Estonian" },
                ["fra"] = new() { F = "Estonienne", M = "Estonien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Eswatini",
                Official = "Kingdom of Eswatini",
                Alternates = ["Swaziland", "weSwatini", "Swatini", "Ngwane", "Umbuso weSwatini"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Eswatini", Official = "Kingdom of Eswatini" },
                    ["ssw"] = new() { Common = "eSwatini", Official = "Umbuso weSwatini" },
                },
            },
            Codes = new() { Alpha2 = "SZ", Alpha3 = "SWZ", Ccn3 = "748", Cioc = "SWZ" },
            Capitals = [new() { Name = "Lobamba" }],
            Flag = new()
            {
                Emoji = "🇸🇿",
                UrlPng = "https://flags.restcountries.com/v5/w640/sz.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sz.svg",
            },
            Region = "Africa",
            Subregion = "Southern Africa",
            Population = 1256174,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "ssw", Name = "Swazi" }],
            Currencies = [new() { Code = "SZL", Name = "Swazi lilangeni", Symbol = "L" }, new() { Code = "ZAR", Name = "South African rand", Symbol = "R" }],
            Borders = ["MOZ", "ZAF"],
            Landlocked = true,
            Area = new() { Kilometers = 17364, Miles = 6704.3 },
            Coordinates = new() { Lat = -26.5, Lng = 31.5 },
            CallingCodes = ["268"],
            Tlds = [".sz"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Swazi", M = "Swazi" },
                ["fra"] = new() { F = "Swazie", M = "Swazie" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Ethiopia",
                Official = "Federal Democratic Republic of Ethiopia",
                Alternates = ["ʾĪtyōṗṗyā", "የኢትዮጵያ ፌዴራላዊ ዲሞክራሲያዊ ሪፐብሊክ"],
                Native = new()
                {
                    ["amh"] = new() { Common = "ኢትዮጵያ", Official = "የኢትዮጵያ ፌዴራላዊ ዲሞክራሲያዊ ሪፐብሊክ" },
                },
            },
            Codes = new() { Alpha2 = "ET", Alpha3 = "ETH", Ccn3 = "231", Cioc = "ETH" },
            Capitals = [new() { Name = "Addis Ababa" }],
            Flag = new()
            {
                Emoji = "🇪🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/et.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/et.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 135472051,
            Languages = [new() { Iso6393 = "amh", Name = "Amharic" }],
            Currencies = [new() { Code = "ETB", Name = "Ethiopian birr", Symbol = "Br" }],
            Borders = ["DJI", "ERI", "KEN", "SOM", "SSD", "SDN"],
            Landlocked = true,
            Area = new() { Kilometers = 1104300, Miles = 426372.4 },
            Coordinates = new() { Lat = 8, Lng = 38 },
            CallingCodes = ["251"],
            Tlds = [".et"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Ethiopian", M = "Ethiopian" },
                ["fra"] = new() { F = "Éthiopienne", M = "Éthiopien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Falkland Islands",
                Official = "Falkland Islands",
                Alternates = ["Islas Malvinas", "Falkland Islands (Malvinas)"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Falkland Islands", Official = "Falkland Islands" },
                },
            },
            Codes = new() { Alpha2 = "FK", Alpha3 = "FLK", Ccn3 = "238", Cioc = "" },
            Capitals = [new() { Name = "Stanley" }],
            Flag = new()
            {
                Emoji = "🇫🇰",
                UrlPng = "https://flags.restcountries.com/v5/w640/fk.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/fk.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 3662,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "FKP", Name = "Falkland Islands pound", Symbol = "£" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 12173, Miles = 4700 },
            Coordinates = new() { Lat = -51.75, Lng = -59 },
            CallingCodes = ["500"],
            Tlds = [".fk"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Falkland Islander", M = "Falkland Islander" },
                ["fra"] = new() { F = "Malouinne", M = "Malouin" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Faroe Islands",
                Official = "Faroe Islands",
                Alternates = ["Føroyar", "Færøerne", "Faeroe Islands"],
                Native = new()
                {
                    ["dan"] = new() { Common = "Færøerne", Official = "Færøerne" },
                    ["fao"] = new() { Common = "Føroyar", Official = "Føroyar" },
                },
            },
            Codes = new() { Alpha2 = "FO", Alpha3 = "FRO", Ccn3 = "234", Cioc = "" },
            Capitals = [new() { Name = "Tórshavn" }],
            Flag = new()
            {
                Emoji = "🇫🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/fo.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/fo.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 54900,
            Languages = [new() { Iso6393 = "dan", Name = "Danish" }, new() { Iso6393 = "fao", Name = "Faroese" }],
            Currencies = [new() { Code = "DKK", Name = "Danish krone", Symbol = "kr" }, new() { Code = "FOK", Name = "Faroese króna", Symbol = "kr" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 1393, Miles = 537.8 },
            Coordinates = new() { Lat = 62, Lng = -7 },
            CallingCodes = ["298"],
            Tlds = [".fo"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Faroese", M = "Faroese" },
                ["fra"] = new() { F = "Féroïenne", M = "Féroïen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Fiji",
                Official = "Republic of Fiji",
                Alternates = ["Viti", "Matanitu ko Viti", "Fijī Gaṇarājya"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Fiji", Official = "Republic of Fiji" },
                    ["fij"] = new() { Common = "Viti", Official = "Matanitu Tugalala o Viti" },
                    ["hif"] = new() { Common = "फिजी", Official = "रिपब्लिक ऑफ फीजी" },
                },
            },
            Codes = new() { Alpha2 = "FJ", Alpha3 = "FJI", Ccn3 = "242", Cioc = "FIJ" },
            Capitals = [new() { Name = "Suva" }],
            Flag = new()
            {
                Emoji = "🇫🇯",
                UrlPng = "https://flags.restcountries.com/v5/w640/fj.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/fj.svg",
            },
            Region = "Oceania",
            Subregion = "Melanesia",
            Population = 933154,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fij", Name = "Fijian" }, new() { Iso6393 = "hif", Name = "Fiji Hindi" }],
            Currencies = [new() { Code = "FJD", Name = "Fijian dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 18272, Miles = 7054.9 },
            Coordinates = new() { Lat = -18, Lng = 175 },
            CallingCodes = ["679"],
            Tlds = [".fj"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Fijian", M = "Fijian" },
                ["fra"] = new() { F = "Fidjienne", M = "Fidjien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Finland",
                Official = "Republic of Finland",
                Alternates = ["Suomi", "Suomen tasavalta", "Republiken Finland"],
                Native = new()
                {
                    ["fin"] = new() { Common = "Suomi", Official = "Suomen tasavalta" },
                    ["swe"] = new() { Common = "Finland", Official = "Republiken Finland" },
                },
            },
            Codes = new() { Alpha2 = "FI", Alpha3 = "FIN", Ccn3 = "246", Cioc = "FIN" },
            Capitals = [new() { Name = "Helsinki" }],
            Flag = new()
            {
                Emoji = "🇫🇮",
                UrlPng = "https://flags.restcountries.com/v5/w640/fi.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/fi.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 5646436,
            Languages = [new() { Iso6393 = "fin", Name = "Finnish" }, new() { Iso6393 = "swe", Name = "Swedish" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["NOR", "SWE", "RUS"],
            Landlocked = false,
            Area = new() { Kilometers = 338424, Miles = 130666.2 },
            Coordinates = new() { Lat = 64, Lng = 26 },
            CallingCodes = ["358"],
            Tlds = [".fi"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Finnish", M = "Finnish" },
                ["fra"] = new() { F = "Finlandaise", M = "Finlandais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "France",
                Official = "French Republic",
                Alternates = ["République française"],
                Native = new()
                {
                    ["fra"] = new() { Common = "France", Official = "République française" },
                },
            },
            Codes = new() { Alpha2 = "FR", Alpha3 = "FRA", Ccn3 = "250", Cioc = "FRA" },
            Capitals = [new() { Name = "Paris" }],
            Flag = new()
            {
                Emoji = "🇫🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/fr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/fr.svg",
            },
            Region = "Europe",
            Subregion = "Western Europe",
            Population = 68720337,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["AND", "BEL", "DEU", "ITA", "LUX", "MCO", "ESP", "CHE"],
            Landlocked = false,
            Area = new() { Kilometers = 551695, Miles = 213010.5 },
            Coordinates = new() { Lat = 46, Lng = 2 },
            CallingCodes = ["33"],
            Tlds = [".fr"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "French", M = "French" },
                ["fra"] = new() { F = "Française", M = "Français" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "French Guiana",
                Official = "Guiana",
                Alternates = ["Guyane"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Guyane française", Official = "Guyane" },
                },
            },
            Codes = new() { Alpha2 = "GF", Alpha3 = "GUF", Ccn3 = "254", Cioc = "" },
            Capitals = [new() { Name = "Cayenne" }],
            Flag = new()
            {
                Emoji = "🇬🇫",
                UrlPng = "https://flags.restcountries.com/v5/w640/gf.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gf.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 295000,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["BRA", "SUR"],
            Landlocked = false,
            Area = new() { Kilometers = 83534, Miles = 32252.6 },
            Coordinates = new() { Lat = 4, Lng = -53 },
            CallingCodes = ["594"],
            Tlds = [".gf"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Guianan", M = "Guianan" },
                ["fra"] = new() { F = "Guyanaise", M = "Guyanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "French Polynesia",
                Official = "French Polynesia",
                Alternates = ["Polynésie française", "Pōrīnetia Farāni"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Polynésie française", Official = "Polynésie française" },
                },
            },
            Codes = new() { Alpha2 = "PF", Alpha3 = "PYF", Ccn3 = "258", Cioc = "" },
            Capitals = [new() { Name = "Papeetē" }],
            Flag = new()
            {
                Emoji = "🇵🇫",
                UrlPng = "https://flags.restcountries.com/v5/w640/pf.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pf.svg",
            },
            Region = "Oceania",
            Subregion = "Polynesia",
            Population = 282465,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XPF", Name = "CFP franc", Symbol = "₣" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 4167, Miles = 1608.9 },
            Coordinates = new() { Lat = -15, Lng = -140 },
            CallingCodes = ["689"],
            Tlds = [".pf"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "French Polynesian", M = "French Polynesian" },
                ["fra"] = new() { F = "Polynésienne", M = "Polynésien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "French Southern and Antarctic Lands",
                Official = "Territory of the French Southern and Antarctic Lands",
                Alternates = ["French Southern Territories"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Terres australes et antarctiques françaises", Official = "Territoire des Terres australes et antarctiques françaises" },
                },
            },
            Codes = new() { Alpha2 = "TF", Alpha3 = "ATF", Ccn3 = "260", Cioc = "" },
            Capitals = [new() { Name = "Port-aux-Français" }],
            Flag = new()
            {
                Emoji = "🇹🇫",
                UrlPng = "https://flags.restcountries.com/v5/w640/tf.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tf.svg",
            },
            Region = "Antarctic",
            Subregion = "",
            Population = 400,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 7747, Miles = 2991.1 },
            Coordinates = new() { Lat = -49.25, Lng = 69.167 },
            CallingCodes = ["262"],
            Tlds = [".tf"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "French", M = "French" },
                ["fra"] = new() { F = "Française", M = "Français" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Gabon",
                Official = "Gabonese Republic",
                Alternates = ["République Gabonaise"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Gabon", Official = "République gabonaise" },
                },
            },
            Codes = new() { Alpha2 = "GA", Alpha3 = "GAB", Ccn3 = "266", Cioc = "GAB" },
            Capitals = [new() { Name = "Libreville" }],
            Flag = new()
            {
                Emoji = "🇬🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/ga.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ga.svg",
            },
            Region = "Africa",
            Subregion = "Middle Africa",
            Population = 2593130,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XAF", Name = "Central African CFA franc", Symbol = "Fr" }],
            Borders = ["CMR", "COG", "GNQ"],
            Landlocked = false,
            Area = new() { Kilometers = 267668, Miles = 103347.2 },
            Coordinates = new() { Lat = -1, Lng = 11.75 },
            CallingCodes = ["241"],
            Tlds = [".ga"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Gabonese", M = "Gabonese" },
                ["fra"] = new() { F = "Gabonaise", M = "Gabonais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Gambia",
                Official = "Republic of the Gambia",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Gambia", Official = "Republic of the Gambia" },
                },
            },
            Codes = new() { Alpha2 = "GM", Alpha3 = "GMB", Ccn3 = "270", Cioc = "GAM" },
            Capitals = [new() { Name = "Banjul" }],
            Flag = new()
            {
                Emoji = "🇬🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/gm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gm.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 2822093,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "GMD", Name = "dalasi", Symbol = "D" }],
            Borders = ["SEN"],
            Landlocked = false,
            Area = new() { Kilometers = 10689, Miles = 4127 },
            Coordinates = new() { Lat = 13.46666666, Lng = -16.56666666 },
            CallingCodes = ["220"],
            Tlds = [".gm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Gambian", M = "Gambian" },
                ["fra"] = new() { F = "Gambienne", M = "Gambien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Georgia",
                Official = "Georgia",
                Alternates = ["Sakartvelo"],
                Native = new()
                {
                    ["kat"] = new() { Common = "საქართველო", Official = "საქართველო" },
                },
            },
            Codes = new() { Alpha2 = "GE", Alpha3 = "GEO", Ccn3 = "268", Cioc = "GEO" },
            Capitals = [new() { Name = "Tbilisi" }],
            Flag = new()
            {
                Emoji = "🇬🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/ge.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ge.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 3935766,
            Languages = [new() { Iso6393 = "kat", Name = "Georgian" }],
            Currencies = [new() { Code = "GEL", Name = "lari", Symbol = "₾" }],
            Borders = ["ARM", "AZE", "RUS", "TUR"],
            Landlocked = false,
            Area = new() { Kilometers = 69700, Miles = 26911.3 },
            Coordinates = new() { Lat = 42, Lng = 43.5 },
            CallingCodes = ["995"],
            Tlds = [".ge"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Georgian", M = "Georgian" },
                ["fra"] = new() { F = "Géorgienne", M = "Géorgien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Germany",
                Official = "Federal Republic of Germany",
                Alternates = ["Bundesrepublik Deutschland"],
                Native = new()
                {
                    ["deu"] = new() { Common = "Deutschland", Official = "Bundesrepublik Deutschland" },
                },
            },
            Codes = new() { Alpha2 = "DE", Alpha3 = "DEU", Ccn3 = "276", Cioc = "GER" },
            Capitals = [new() { Name = "Berlin" }],
            Flag = new()
            {
                Emoji = "🇩🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/de.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/de.svg",
            },
            Region = "Europe",
            Subregion = "Western Europe",
            Population = 83491249,
            Languages = [new() { Iso6393 = "deu", Name = "German" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["AUT", "BEL", "CZE", "DNK", "FRA", "LUX", "NLD", "POL", "CHE"],
            Landlocked = false,
            Area = new() { Kilometers = 357114, Miles = 137882.4 },
            Coordinates = new() { Lat = 51, Lng = 9 },
            CallingCodes = ["49"],
            Tlds = [".de"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "German", M = "German" },
                ["fra"] = new() { F = "Allemande", M = "Allemand" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Ghana",
                Official = "Republic of Ghana",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Ghana", Official = "Republic of Ghana" },
                },
            },
            Codes = new() { Alpha2 = "GH", Alpha3 = "GHA", Ccn3 = "288", Cioc = "GHA" },
            Capitals = [new() { Name = "Accra" }],
            Flag = new()
            {
                Emoji = "🇬🇭",
                UrlPng = "https://flags.restcountries.com/v5/w640/gh.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gh.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 35064272,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "GHS", Name = "Ghanaian cedi", Symbol = "₵" }],
            Borders = ["BFA", "CIV", "TGO"],
            Landlocked = false,
            Area = new() { Kilometers = 238533, Miles = 92098.1 },
            Coordinates = new() { Lat = 8, Lng = -2 },
            CallingCodes = ["233"],
            Tlds = [".gh"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Ghanaian", M = "Ghanaian" },
                ["fra"] = new() { F = "Ghanéenne", M = "Ghanéen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Gibraltar",
                Official = "Gibraltar",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Gibraltar", Official = "Gibraltar" },
                },
            },
            Codes = new() { Alpha2 = "GI", Alpha3 = "GIB", Ccn3 = "292", Cioc = "" },
            Capitals = [new() { Name = "Gibraltar" }],
            Flag = new()
            {
                Emoji = "🇬🇮",
                UrlPng = "https://flags.restcountries.com/v5/w640/gi.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gi.svg",
            },
            Region = "Europe",
            Subregion = "Southern Europe",
            Population = 40126,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "GIP", Name = "Gibraltar pound", Symbol = "£" }],
            Borders = ["ESP"],
            Landlocked = false,
            Area = new() { Kilometers = 6, Miles = 2.3 },
            Coordinates = new() { Lat = 36.13333333, Lng = -5.35 },
            CallingCodes = ["350"],
            Tlds = [".gi"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Gibraltar", M = "Gibraltar" },
                ["fra"] = new() { F = "Gibraltarienne", M = "Gibraltarien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Greece",
                Official = "Hellenic Republic",
                Alternates = ["Elláda", "Ελληνική Δημοκρατία"],
                Native = new()
                {
                    ["ell"] = new() { Common = "Ελλάδα", Official = "Ελληνική Δημοκρατία" },
                },
            },
            Codes = new() { Alpha2 = "GR", Alpha3 = "GRC", Ccn3 = "300", Cioc = "GRE" },
            Capitals = [new() { Name = "Athens" }],
            Flag = new()
            {
                Emoji = "🇬🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/gr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gr.svg",
            },
            Region = "Europe",
            Subregion = "Southern Europe",
            Population = 10413962,
            Languages = [new() { Iso6393 = "ell", Name = "Greek" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["ALB", "BGR", "TUR", "MKD"],
            Landlocked = false,
            Area = new() { Kilometers = 131990, Miles = 50961.6 },
            Coordinates = new() { Lat = 39, Lng = 22 },
            CallingCodes = ["30"],
            Tlds = [".gr"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Greek", M = "Greek" },
                ["fra"] = new() { F = "Grecque", M = "Grec" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Greenland",
                Official = "Greenland",
                Alternates = ["Grønland"],
                Native = new()
                {
                    ["kal"] = new() { Common = "Kalaallit Nunaat", Official = "Kalaallit Nunaat" },
                },
            },
            Codes = new() { Alpha2 = "GL", Alpha3 = "GRL", Ccn3 = "304", Cioc = "" },
            Capitals = [new() { Name = "Nuuk" }],
            Flag = new()
            {
                Emoji = "🇬🇱",
                UrlPng = "https://flags.restcountries.com/v5/w640/gl.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gl.svg",
            },
            Region = "Americas",
            Subregion = "North America",
            Population = 56831,
            Languages = [new() { Iso6393 = "kal", Name = "Greenlandic" }],
            Currencies = [new() { Code = "DKK", Name = "krone", Symbol = "kr." }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 2166086, Miles = 836330.1 },
            Coordinates = new() { Lat = 72, Lng = -40 },
            CallingCodes = ["299"],
            Tlds = [".gl"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Greenlandic", M = "Greenlandic" },
                ["fra"] = new() { F = "Groenlandaise", M = "Groenlandais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Grenada",
                Official = "Grenada",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Grenada", Official = "Grenada" },
                },
            },
            Codes = new() { Alpha2 = "GD", Alpha3 = "GRD", Ccn3 = "308", Cioc = "GRN" },
            Capitals = [new() { Name = "St. George's" }],
            Flag = new()
            {
                Emoji = "🇬🇩",
                UrlPng = "https://flags.restcountries.com/v5/w640/gd.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gd.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 117303,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "XCD", Name = "Eastern Caribbean dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 344, Miles = 132.8 },
            Coordinates = new() { Lat = 12.11666666, Lng = -61.66666666 },
            CallingCodes = ["1473"],
            Tlds = [".gd"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Grenadian", M = "Grenadian" },
                ["fra"] = new() { F = "Grenadienne", M = "Grenadien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Guadeloupe",
                Official = "Guadeloupe",
                Alternates = ["Gwadloup"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Guadeloupe", Official = "Guadeloupe" },
                },
            },
            Codes = new() { Alpha2 = "GP", Alpha3 = "GLP", Ccn3 = "312", Cioc = "" },
            Capitals = [new() { Name = "Basse-Terre" }],
            Flag = new()
            {
                Emoji = "🇬🇵",
                UrlPng = "https://flags.restcountries.com/v5/w640/gp.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gp.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 384000,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 1628, Miles = 628.6 },
            Coordinates = new() { Lat = 16.25, Lng = -61.583333 },
            CallingCodes = ["590"],
            Tlds = [".gp"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Guadeloupian", M = "Guadeloupian" },
                ["fra"] = new() { F = "Guadeloupéenne", M = "Guadeloupéen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Guam",
                Official = "Guam",
                Alternates = ["Guåhån"],
                Native = new()
                {
                    ["cha"] = new() { Common = "Guåhån", Official = "Guåhån" },
                    ["eng"] = new() { Common = "Guam", Official = "Guam" },
                    ["spa"] = new() { Common = "Guam", Official = "Guam" },
                },
            },
            Codes = new() { Alpha2 = "GU", Alpha3 = "GUM", Ccn3 = "316", Cioc = "GUM" },
            Capitals = [new() { Name = "Hagåtña" }],
            Flag = new()
            {
                Emoji = "🇬🇺",
                UrlPng = "https://flags.restcountries.com/v5/w640/gu.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gu.svg",
            },
            Region = "Oceania",
            Subregion = "Micronesia",
            Population = 168999,
            Languages = [new() { Iso6393 = "cha", Name = "Chamorro" }, new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 549, Miles = 212 },
            Coordinates = new() { Lat = 13.46666666, Lng = 144.78333333 },
            CallingCodes = ["1671"],
            Tlds = [".gu"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Guamanian", M = "Guamanian" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Guatemala",
                Official = "Republic of Guatemala",
                Alternates = [],
                Native = new()
                {
                    ["spa"] = new() { Common = "Guatemala", Official = "República de Guatemala" },
                },
            },
            Codes = new() { Alpha2 = "GT", Alpha3 = "GTM", Ccn3 = "320", Cioc = "GUA" },
            Capitals = [new() { Name = "Guatemala City" }],
            Flag = new()
            {
                Emoji = "🇬🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/gt.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gt.svg",
            },
            Region = "Americas",
            Subregion = "Central America",
            Population = 18687881,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "GTQ", Name = "Guatemalan quetzal", Symbol = "Q" }],
            Borders = ["BLZ", "SLV", "HND", "MEX"],
            Landlocked = false,
            Area = new() { Kilometers = 108889, Miles = 42042.3 },
            Coordinates = new() { Lat = 15.5, Lng = -90.25 },
            CallingCodes = ["502"],
            Tlds = [".gt"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Guatemalan", M = "Guatemalan" },
                ["fra"] = new() { F = "Guatémaltèque", M = "Guatémaltèque" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Guernsey",
                Official = "Bailiwick of Guernsey",
                Alternates = ["Bailliage de Guernesey"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Guernsey", Official = "Bailiwick of Guernsey" },
                    ["fra"] = new() { Common = "Guernesey", Official = "Bailliage de Guernesey" },
                    ["nfr"] = new() { Common = "Dgèrnésiais", Official = "Dgèrnésiais" },
                },
            },
            Codes = new() { Alpha2 = "GG", Alpha3 = "GGY", Ccn3 = "831", Cioc = "" },
            Capitals = [new() { Name = "St. Peter Port" }],
            Flag = new()
            {
                Emoji = "🇬🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/gg.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gg.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 63000,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "nfr", Name = "Guernésiais" }],
            Currencies = [new() { Code = "GBP", Name = "British pound", Symbol = "£" }, new() { Code = "GGP", Name = "Guernsey pound", Symbol = "£" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 78, Miles = 30.1 },
            Coordinates = new() { Lat = 49.46666666, Lng = -2.58333333 },
            CallingCodes = ["44"],
            Tlds = [".gg"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Channel Islander", M = "Channel Islander" },
                ["fra"] = new() { F = "Guernesiaise", M = "Guernesiais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Guinea",
                Official = "Republic of Guinea",
                Alternates = ["République de Guinée"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Guinée", Official = "République de Guinée" },
                },
            },
            Codes = new() { Alpha2 = "GN", Alpha3 = "GIN", Ccn3 = "324", Cioc = "GUI" },
            Capitals = [new() { Name = "Conakry" }],
            Flag = new()
            {
                Emoji = "🇬🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/gn.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gn.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 15099727,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "GNF", Name = "Guinean franc", Symbol = "Fr" }],
            Borders = ["CIV", "GNB", "LBR", "MLI", "SEN", "SLE"],
            Landlocked = false,
            Area = new() { Kilometers = 245857, Miles = 94925.9 },
            Coordinates = new() { Lat = 11, Lng = -10 },
            CallingCodes = ["224"],
            Tlds = [".gn"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Guinean", M = "Guinean" },
                ["fra"] = new() { F = "Guinéenne", M = "Guinéen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Guinea-Bissau",
                Official = "Republic of Guinea-Bissau",
                Alternates = ["República da Guiné-Bissau"],
                Native = new()
                {
                    ["por"] = new() { Common = "Guiné-Bissau", Official = "República da Guiné-Bissau" },
                    ["pov"] = new() { Common = "Guiné-Bissau", Official = "República da Guiné-Bissau" },
                },
            },
            Codes = new() { Alpha2 = "GW", Alpha3 = "GNB", Ccn3 = "624", Cioc = "GBS" },
            Capitals = [new() { Name = "Bissau" }],
            Flag = new()
            {
                Emoji = "🇬🇼",
                UrlPng = "https://flags.restcountries.com/v5/w640/gw.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gw.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 2249515,
            Languages = [new() { Iso6393 = "por", Name = "Portuguese" }, new() { Iso6393 = "pov", Name = "Upper Guinea Creole" }],
            Currencies = [new() { Code = "XOF", Name = "West African CFA franc", Symbol = "Fr" }],
            Borders = ["GIN", "SEN"],
            Landlocked = false,
            Area = new() { Kilometers = 36125, Miles = 13947.9 },
            Coordinates = new() { Lat = 12, Lng = -15 },
            CallingCodes = ["245"],
            Tlds = [".gw"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Guinea-Bissauan", M = "Guinea-Bissauan" },
                ["fra"] = new() { F = "Bissau-Guinéenne", M = "Bissau-Guinéen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Guyana",
                Official = "Co-operative Republic of Guyana",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Guyana", Official = "Co-operative Republic of Guyana" },
                },
            },
            Codes = new() { Alpha2 = "GY", Alpha3 = "GUY", Ccn3 = "328", Cioc = "GUY" },
            Capitals = [new() { Name = "Georgetown" }],
            Flag = new()
            {
                Emoji = "🇬🇾",
                UrlPng = "https://flags.restcountries.com/v5/w640/gy.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gy.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 835986,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "GYD", Name = "Guyanese dollar", Symbol = "$" }],
            Borders = ["BRA", "SUR", "VEN"],
            Landlocked = false,
            Area = new() { Kilometers = 214969, Miles = 83000 },
            Coordinates = new() { Lat = 5, Lng = -59 },
            CallingCodes = ["592"],
            Tlds = [".gy"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Guyanese", M = "Guyanese" },
                ["fra"] = new() { F = "Guyanienne", M = "Guyanien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Haiti",
                Official = "Republic of Haiti",
                Alternates = ["République d'Haïti", "Repiblik Ayiti"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Haïti", Official = "République d'Haïti" },
                    ["hat"] = new() { Common = "Ayiti", Official = "Repiblik Ayiti" },
                },
            },
            Codes = new() { Alpha2 = "HT", Alpha3 = "HTI", Ccn3 = "332", Cioc = "HAI" },
            Capitals = [new() { Name = "Port-au-Prince" }],
            Flag = new()
            {
                Emoji = "🇭🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/ht.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ht.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 11906095,
            Languages = [new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "hat", Name = "Haitian Creole" }],
            Currencies = [new() { Code = "HTG", Name = "Haitian gourde", Symbol = "G" }],
            Borders = ["DOM"],
            Landlocked = false,
            Area = new() { Kilometers = 27750, Miles = 10714.3 },
            Coordinates = new() { Lat = 19, Lng = -72.41666666 },
            CallingCodes = ["509"],
            Tlds = [".ht"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Haitian", M = "Haitian" },
                ["fra"] = new() { F = "Haïtienne", M = "Haïtien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Heard Island and McDonald Islands",
                Official = "Heard Island and McDonald Islands",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Heard Island and McDonald Islands", Official = "Heard Island and McDonald Islands" },
                },
            },
            Codes = new() { Alpha2 = "HM", Alpha3 = "HMD", Ccn3 = "334", Cioc = "" },
            Capitals = [],
            Flag = new()
            {
                Emoji = "🇭🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/hm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/hm.svg",
            },
            Region = "Antarctic",
            Subregion = "",
            Population = 0,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 412, Miles = 159.1 },
            Coordinates = new() { Lat = -53.1, Lng = 72.51666666 },
            CallingCodes = [],
            Tlds = [".hm", ".aq"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Heard and McDonald Islander", M = "Heard and McDonald Islander" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Honduras",
                Official = "Republic of Honduras",
                Alternates = ["República de Honduras"],
                Native = new()
                {
                    ["spa"] = new() { Common = "Honduras", Official = "República de Honduras" },
                },
            },
            Codes = new() { Alpha2 = "HN", Alpha3 = "HND", Ccn3 = "340", Cioc = "HON" },
            Capitals = [new() { Name = "Tegucigalpa" }],
            Flag = new()
            {
                Emoji = "🇭🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/hn.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/hn.svg",
            },
            Region = "Americas",
            Subregion = "Central America",
            Population = 11005850,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "HNL", Name = "Honduran lempira", Symbol = "L" }],
            Borders = ["GTM", "SLV", "NIC"],
            Landlocked = false,
            Area = new() { Kilometers = 112492, Miles = 43433.4 },
            Coordinates = new() { Lat = 15, Lng = -86.5 },
            CallingCodes = ["504"],
            Tlds = [".hn"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Honduran", M = "Honduran" },
                ["fra"] = new() { F = "Hondurienne", M = "Hondurien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Hong Kong",
                Official = "Hong Kong Special Administrative Region of the People's Republic of China",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Hong Kong", Official = "Hong Kong Special Administrative Region of the People's Republic of China" },
                    ["zho"] = new() { Common = "香港", Official = "中华人民共和国香港特别行政区" },
                },
            },
            Codes = new() { Alpha2 = "HK", Alpha3 = "HKG", Ccn3 = "344", Cioc = "HKG" },
            Capitals = [new() { Name = "City of Victoria" }],
            Flag = new()
            {
                Emoji = "🇭🇰",
                UrlPng = "https://flags.restcountries.com/v5/w640/hk.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/hk.svg",
            },
            Region = "Asia",
            Subregion = "Eastern Asia",
            Population = 7498900,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "zho", Name = "Chinese" }],
            Currencies = [new() { Code = "HKD", Name = "Hong Kong dollar", Symbol = "$" }],
            Borders = ["CHN"],
            Landlocked = false,
            Area = new() { Kilometers = 1104, Miles = 426.3 },
            Coordinates = new() { Lat = 22.267, Lng = 114.188 },
            CallingCodes = ["852"],
            Tlds = [".hk", ".香港"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Hong Konger", M = "Hong Konger" },
                ["fra"] = new() { F = "Hongkongaise", M = "Hongkongais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Hungary",
                Official = "Hungary",
                Alternates = [],
                Native = new()
                {
                    ["hun"] = new() { Common = "Magyarország", Official = "Magyarország" },
                },
            },
            Codes = new() { Alpha2 = "HU", Alpha3 = "HUN", Ccn3 = "348", Cioc = "HUN" },
            Capitals = [new() { Name = "Budapest" }],
            Flag = new()
            {
                Emoji = "🇭🇺",
                UrlPng = "https://flags.restcountries.com/v5/w640/hu.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/hu.svg",
            },
            Region = "Europe",
            Subregion = "Central Europe",
            Population = 9514251,
            Languages = [new() { Iso6393 = "hun", Name = "Hungarian" }],
            Currencies = [new() { Code = "HUF", Name = "Hungarian forint", Symbol = "Ft" }],
            Borders = ["AUT", "HRV", "ROU", "SRB", "SVK", "SVN", "UKR"],
            Landlocked = true,
            Area = new() { Kilometers = 93028, Miles = 35918.3 },
            Coordinates = new() { Lat = 47, Lng = 20 },
            CallingCodes = ["36"],
            Tlds = [".hu"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Hungarian", M = "Hungarian" },
                ["fra"] = new() { F = "Hongroise", M = "Hongrois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Iceland",
                Official = "Iceland",
                Alternates = ["Island", "Republic of Iceland", "Lýðveldið Ísland"],
                Native = new()
                {
                    ["isl"] = new() { Common = "Ísland", Official = "Ísland" },
                },
            },
            Codes = new() { Alpha2 = "IS", Alpha3 = "ISL", Ccn3 = "352", Cioc = "ISL" },
            Capitals = [new() { Name = "Reykjavik" }],
            Flag = new()
            {
                Emoji = "🇮🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/is.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/is.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 392404,
            Languages = [new() { Iso6393 = "isl", Name = "Icelandic" }],
            Currencies = [new() { Code = "ISK", Name = "Icelandic króna", Symbol = "kr" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 103000, Miles = 39768.5 },
            Coordinates = new() { Lat = 65, Lng = -18 },
            CallingCodes = ["354"],
            Tlds = [".is"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Icelander", M = "Icelander" },
                ["fra"] = new() { F = "Islandaise", M = "Islandais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "India",
                Official = "Republic of India",
                Alternates = ["Bhārat", "Bharat Ganrajya", "இந்தியா"],
                Native = new()
                {
                    ["eng"] = new() { Common = "India", Official = "Republic of India" },
                    ["hin"] = new() { Common = "भारत", Official = "भारत गणराज्य" },
                    ["tam"] = new() { Common = "இந்தியா", Official = "இந்தியக் குடியரசு" },
                },
            },
            Codes = new() { Alpha2 = "IN", Alpha3 = "IND", Ccn3 = "356", Cioc = "IND" },
            Capitals = [new() { Name = "New Delhi" }],
            Flag = new()
            {
                Emoji = "🇮🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/in.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/in.svg",
            },
            Region = "Asia",
            Subregion = "Southern Asia",
            Population = 1463865525,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "hin", Name = "Hindi" }, new() { Iso6393 = "tam", Name = "Tamil" }],
            Currencies = [new() { Code = "INR", Name = "Indian rupee", Symbol = "₹" }],
            Borders = ["BGD", "BTN", "MMR", "CHN", "NPL", "PAK"],
            Landlocked = false,
            Area = new() { Kilometers = 3287590, Miles = 1269345.1 },
            Coordinates = new() { Lat = 20, Lng = 77 },
            CallingCodes = ["91"],
            Tlds = [".in"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Indian", M = "Indian" },
                ["fra"] = new() { F = "Indienne", M = "Indien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Indonesia",
                Official = "Republic of Indonesia",
                Alternates = ["Republik Indonesia"],
                Native = new()
                {
                    ["ind"] = new() { Common = "Indonesia", Official = "Republik Indonesia" },
                },
            },
            Codes = new() { Alpha2 = "ID", Alpha3 = "IDN", Ccn3 = "360", Cioc = "INA" },
            Capitals = [new() { Name = "Jakarta" }],
            Flag = new()
            {
                Emoji = "🇮🇩",
                UrlPng = "https://flags.restcountries.com/v5/w640/id.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/id.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 285721236,
            Languages = [new() { Iso6393 = "ind", Name = "Indonesian" }],
            Currencies = [new() { Code = "IDR", Name = "Indonesian rupiah", Symbol = "Rp" }],
            Borders = ["TLS", "MYS", "PNG"],
            Landlocked = false,
            Area = new() { Kilometers = 1904569, Miles = 735357.9 },
            Coordinates = new() { Lat = -5, Lng = 120 },
            CallingCodes = ["62"],
            Tlds = [".id"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Indonesian", M = "Indonesian" },
                ["fra"] = new() { F = "Indonésienne", M = "Indonésien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Iran",
                Official = "Islamic Republic of Iran",
                Alternates = ["Iran, Islamic Republic of", "Jomhuri-ye Eslāmi-ye Irān"],
                Native = new()
                {
                    ["fas"] = new() { Common = "ایران", Official = "جمهوری اسلامی ایران" },
                },
            },
            Codes = new() { Alpha2 = "IR", Alpha3 = "IRN", Ccn3 = "364", Cioc = "IRI" },
            Capitals = [new() { Name = "Tehran" }],
            Flag = new()
            {
                Emoji = "🇮🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/ir.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ir.svg",
            },
            Region = "Asia",
            Subregion = "Southern Asia",
            Population = 92417681,
            Languages = [new() { Iso6393 = "fas", Name = "Persian (Farsi)" }],
            Currencies = [new() { Code = "IRR", Name = "Iranian rial", Symbol = "﷼" }],
            Borders = ["AFG", "ARM", "AZE", "IRQ", "PAK", "TUR", "TKM"],
            Landlocked = false,
            Area = new() { Kilometers = 1648195, Miles = 636371.4 },
            Coordinates = new() { Lat = 32, Lng = 53 },
            CallingCodes = ["98"],
            Tlds = [".ir", "ایران."],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Iranian", M = "Iranian" },
                ["fra"] = new() { F = "Iranienne", M = "Iranien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Iraq",
                Official = "Republic of Iraq",
                Alternates = ["Jumhūriyyat al-‘Irāq"],
                Native = new()
                {
                    ["ara"] = new() { Common = "العراق", Official = "جمهورية العراق" },
                    ["arc"] = new() { Common = "ܩܘܼܛܢܵܐ", Official = "ܩܘܼܛܢܵܐ ܐܝܼܪܲܩ" },
                    ["ckb"] = new() { Common = "کۆماری", Official = "کۆماری عێراق" },
                },
            },
            Codes = new() { Alpha2 = "IQ", Alpha3 = "IRQ", Ccn3 = "368", Cioc = "IRQ" },
            Capitals = [new() { Name = "Baghdad" }],
            Flag = new()
            {
                Emoji = "🇮🇶",
                UrlPng = "https://flags.restcountries.com/v5/w640/iq.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/iq.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 47020774,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }, new() { Iso6393 = "arc", Name = "Aramaic" }, new() { Iso6393 = "ckb", Name = "Sorani" }],
            Currencies = [new() { Code = "IQD", Name = "Iraqi dinar", Symbol = "ع.د" }],
            Borders = ["IRN", "JOR", "KWT", "SAU", "SYR", "TUR"],
            Landlocked = false,
            Area = new() { Kilometers = 438317, Miles = 169235.1 },
            Coordinates = new() { Lat = 33, Lng = 44 },
            CallingCodes = ["964"],
            Tlds = [".iq"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Iraqi", M = "Iraqi" },
                ["fra"] = new() { F = "Irakienne", M = "Irakien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Ireland",
                Official = "Republic of Ireland",
                Alternates = ["Éire", "Poblacht na hÉireann"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Ireland", Official = "Republic of Ireland" },
                    ["gle"] = new() { Common = "Éire", Official = "Poblacht na hÉireann" },
                },
            },
            Codes = new() { Alpha2 = "IE", Alpha3 = "IRL", Ccn3 = "372", Cioc = "IRL" },
            Capitals = [new() { Name = "Dublin" }],
            Flag = new()
            {
                Emoji = "🇮🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/ie.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ie.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 5484367,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "gle", Name = "Irish" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["GBR"],
            Landlocked = false,
            Area = new() { Kilometers = 70273, Miles = 27132.5 },
            Coordinates = new() { Lat = 53, Lng = -8 },
            CallingCodes = ["353"],
            Tlds = [".ie"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Irish", M = "Irish" },
                ["fra"] = new() { F = "Irlandaise", M = "Irlandais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Isle of Man",
                Official = "Isle of Man",
                Alternates = ["Ellan Vannin", "Mann", "Mannin"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Isle of Man", Official = "Isle of Man" },
                    ["glv"] = new() { Common = "Mannin", Official = "Ellan Vannin or Mannin" },
                },
            },
            Codes = new() { Alpha2 = "IM", Alpha3 = "IMN", Ccn3 = "833", Cioc = "" },
            Capitals = [new() { Name = "Douglas" }],
            Flag = new()
            {
                Emoji = "🇮🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/im.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/im.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 84118,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "glv", Name = "Manx" }],
            Currencies = [new() { Code = "GBP", Name = "British pound", Symbol = "£" }, new() { Code = "IMP", Name = "Manx pound", Symbol = "£" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 572, Miles = 220.9 },
            Coordinates = new() { Lat = 54.25, Lng = -4.5 },
            CallingCodes = ["44"],
            Tlds = [".im"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Manx", M = "Manx" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Israel",
                Official = "State of Israel",
                Alternates = ["Medīnat Yisrā'el"],
                Native = new()
                {
                    ["ara"] = new() { Common = "إسرائيل", Official = "دولة إسرائيل" },
                    ["heb"] = new() { Common = "ישראל", Official = "מדינת ישראל" },
                },
            },
            Codes = new() { Alpha2 = "IL", Alpha3 = "ISR", Ccn3 = "376", Cioc = "ISR" },
            Capitals = [new() { Name = "Jerusalem" }],
            Flag = new()
            {
                Emoji = "🇮🇱",
                UrlPng = "https://flags.restcountries.com/v5/w640/il.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/il.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 10122800,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }, new() { Iso6393 = "heb", Name = "Hebrew" }],
            Currencies = [new() { Code = "ILS", Name = "Israeli new shekel", Symbol = "₪" }],
            Borders = ["EGY", "JOR", "LBN", "PSE", "SYR"],
            Landlocked = false,
            Area = new() { Kilometers = 20770, Miles = 8019.3 },
            Coordinates = new() { Lat = 31.47, Lng = 35.13 },
            CallingCodes = ["972"],
            Tlds = [".il"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Israeli", M = "Israeli" },
                ["fra"] = new() { F = "Israélienne", M = "Israélien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Italy",
                Official = "Italian Republic",
                Alternates = ["Repubblica italiana"],
                Native = new()
                {
                    ["ita"] = new() { Common = "Italia", Official = "Repubblica italiana" },
                },
            },
            Codes = new() { Alpha2 = "IT", Alpha3 = "ITA", Ccn3 = "380", Cioc = "ITA" },
            Capitals = [new() { Name = "Rome" }],
            Flag = new()
            {
                Emoji = "🇮🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/it.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/it.svg",
            },
            Region = "Europe",
            Subregion = "Southern Europe",
            Population = 58915656,
            Languages = [new() { Iso6393 = "ita", Name = "Italian" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["AUT", "FRA", "SMR", "SVN", "CHE", "VAT"],
            Landlocked = false,
            Area = new() { Kilometers = 301336, Miles = 116346.4 },
            Coordinates = new() { Lat = 42.83333333, Lng = 12.83333333 },
            CallingCodes = ["39"],
            Tlds = [".it"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Italian", M = "Italian" },
                ["fra"] = new() { F = "Italienne", M = "Italien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Ivory Coast",
                Official = "Republic of Côte d'Ivoire",
                Alternates = ["Côte d'Ivoire", "Cote d'Ivoire", "République de Côte d'Ivoire"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Côte d'Ivoire", Official = "République de Côte d'Ivoire" },
                },
            },
            Codes = new() { Alpha2 = "CI", Alpha3 = "CIV", Ccn3 = "384", Cioc = "CIV" },
            Capitals = [new() { Name = "Yamoussoukro" }],
            Flag = new()
            {
                Emoji = "🇨🇮",
                UrlPng = "https://flags.restcountries.com/v5/w640/ci.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ci.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 32711547,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XOF", Name = "West African CFA franc", Symbol = "Fr" }],
            Borders = ["BFA", "GHA", "GIN", "LBR", "MLI"],
            Landlocked = false,
            Area = new() { Kilometers = 322463, Miles = 124503.6 },
            Coordinates = new() { Lat = 8, Lng = -5 },
            CallingCodes = ["225"],
            Tlds = [".ci"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Ivorian", M = "Ivorian" },
                ["fra"] = new() { F = "Ivoirienne", M = "Ivoirien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Jamaica",
                Official = "Jamaica",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Jamaica", Official = "Jamaica" },
                    ["jam"] = new() { Common = "Jamaica", Official = "Jamaica" },
                },
            },
            Codes = new() { Alpha2 = "JM", Alpha3 = "JAM", Ccn3 = "388", Cioc = "JAM" },
            Capitals = [new() { Name = "Kingston" }],
            Flag = new()
            {
                Emoji = "🇯🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/jm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/jm.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 2837077,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "jam", Name = "Jamaican Patois" }],
            Currencies = [new() { Code = "JMD", Name = "Jamaican dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 10991, Miles = 4243.6 },
            Coordinates = new() { Lat = 18.25, Lng = -77.5 },
            CallingCodes = ["1876"],
            Tlds = [".jm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Jamaican", M = "Jamaican" },
                ["fra"] = new() { F = "Jamaïcaine", M = "Jamaïcain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Japan",
                Official = "Japan",
                Alternates = ["Nippon", "Nihon"],
                Native = new()
                {
                    ["jpn"] = new() { Common = "日本", Official = "日本" },
                },
            },
            Codes = new() { Alpha2 = "JP", Alpha3 = "JPN", Ccn3 = "392", Cioc = "JPN" },
            Capitals = [new() { Name = "Tokyo" }],
            Flag = new()
            {
                Emoji = "🇯🇵",
                UrlPng = "https://flags.restcountries.com/v5/w640/jp.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/jp.svg",
            },
            Region = "Asia",
            Subregion = "Eastern Asia",
            Population = 123366734,
            Languages = [new() { Iso6393 = "jpn", Name = "Japanese" }],
            Currencies = [new() { Code = "JPY", Name = "Japanese yen", Symbol = "¥" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 377930, Miles = 145919.5 },
            Coordinates = new() { Lat = 36, Lng = 138 },
            CallingCodes = ["81"],
            Tlds = [".jp", ".みんな"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Japanese", M = "Japanese" },
                ["fra"] = new() { F = "Japonaise", M = "Japonais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Jersey",
                Official = "Bailiwick of Jersey",
                Alternates = ["Bailliage de Jersey", "Bailliage dé Jèrri"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Jersey", Official = "Bailiwick of Jersey" },
                    ["fra"] = new() { Common = "Jersey", Official = "Bailliage de Jersey" },
                    ["nrf"] = new() { Common = "Jèrri", Official = "Bailliage dé Jèrri" },
                },
            },
            Codes = new() { Alpha2 = "JE", Alpha3 = "JEY", Ccn3 = "832", Cioc = "" },
            Capitals = [new() { Name = "Saint Helier" }],
            Flag = new()
            {
                Emoji = "🇯🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/je.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/je.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 103000,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "nrf", Name = "Jèrriais" }],
            Currencies = [new() { Code = "GBP", Name = "British pound", Symbol = "£" }, new() { Code = "JEP", Name = "Jersey pound", Symbol = "£" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 116, Miles = 44.8 },
            Coordinates = new() { Lat = 49.25, Lng = -2.16666666 },
            CallingCodes = ["44"],
            Tlds = [".je"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Channel Islander", M = "Channel Islander" },
                ["fra"] = new() { F = "Jersiaise", M = "Jersiais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Jordan",
                Official = "Hashemite Kingdom of Jordan",
                Alternates = ["al-Mamlakah al-Urdunīyah al-Hāshimīyah"],
                Native = new()
                {
                    ["ara"] = new() { Common = "الأردن", Official = "المملكة الأردنية الهاشمية" },
                },
            },
            Codes = new() { Alpha2 = "JO", Alpha3 = "JOR", Ccn3 = "400", Cioc = "JOR" },
            Capitals = [new() { Name = "Amman" }],
            Flag = new()
            {
                Emoji = "🇯🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/jo.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/jo.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 11520684,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "JOD", Name = "Jordanian dinar", Symbol = "د.ا" }],
            Borders = ["IRQ", "ISR", "PSE", "SAU", "SYR"],
            Landlocked = false,
            Area = new() { Kilometers = 89342, Miles = 34495.1 },
            Coordinates = new() { Lat = 31, Lng = 36 },
            CallingCodes = ["962"],
            Tlds = [".jo", "الاردن."],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Jordanian", M = "Jordanian" },
                ["fra"] = new() { F = "Jordanienne", M = "Jordanien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Kazakhstan",
                Official = "Republic of Kazakhstan",
                Alternates = ["Qazaqstan", "Казахстан", "Қазақстан Республикасы", "Qazaqstan Respublïkası", "Республика Казахстан", "Respublika Kazakhstan"],
                Native = new()
                {
                    ["kaz"] = new() { Common = "Қазақстан", Official = "Қазақстан Республикасы" },
                    ["rus"] = new() { Common = "Казахстан", Official = "Республика Казахстан" },
                },
            },
            Codes = new() { Alpha2 = "KZ", Alpha3 = "KAZ", Ccn3 = "398", Cioc = "KAZ" },
            Capitals = [new() { Name = "Astana" }],
            Flag = new()
            {
                Emoji = "🇰🇿",
                UrlPng = "https://flags.restcountries.com/v5/w640/kz.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/kz.svg",
            },
            Region = "Asia",
            Subregion = "Central Asia",
            Population = 20843754,
            Languages = [new() { Iso6393 = "kaz", Name = "Kazakh" }, new() { Iso6393 = "rus", Name = "Russian" }],
            Currencies = [new() { Code = "KZT", Name = "Kazakhstani tenge", Symbol = "₸" }],
            Borders = ["CHN", "KGZ", "RUS", "TKM", "UZB"],
            Landlocked = true,
            Area = new() { Kilometers = 2724900, Miles = 1052089.3 },
            Coordinates = new() { Lat = 48, Lng = 68 },
            CallingCodes = ["76", "77"],
            Tlds = [".kz", ".қаз"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Kazakhstani", M = "Kazakhstani" },
                ["fra"] = new() { F = "Kazakhstanaise", M = "Kazakhstanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Kenya",
                Official = "Republic of Kenya",
                Alternates = ["Jamhuri ya Kenya"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Kenya", Official = "Republic of Kenya" },
                    ["swa"] = new() { Common = "Kenya", Official = "Republic of Kenya" },
                },
            },
            Codes = new() { Alpha2 = "KE", Alpha3 = "KEN", Ccn3 = "404", Cioc = "KEN" },
            Capitals = [new() { Name = "Nairobi" }],
            Flag = new()
            {
                Emoji = "🇰🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/ke.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ke.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 57532493,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "swa", Name = "Swahili" }],
            Currencies = [new() { Code = "KES", Name = "Kenyan shilling", Symbol = "Sh" }],
            Borders = ["ETH", "SOM", "SSD", "TZA", "UGA"],
            Landlocked = false,
            Area = new() { Kilometers = 580367, Miles = 224080.9 },
            Coordinates = new() { Lat = 1, Lng = 38 },
            CallingCodes = ["254"],
            Tlds = [".ke"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Kenyan", M = "Kenyan" },
                ["fra"] = new() { F = "Kényane", M = "Kényan" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Kiribati",
                Official = "Independent and Sovereign Republic of Kiribati",
                Alternates = ["Republic of Kiribati", "Ribaberiki Kiribati"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Kiribati", Official = "Independent and Sovereign Republic of Kiribati" },
                    ["gil"] = new() { Common = "Kiribati", Official = "Ribaberiki Kiribati" },
                },
            },
            Codes = new() { Alpha2 = "KI", Alpha3 = "KIR", Ccn3 = "296", Cioc = "KIR" },
            Capitals = [new() { Name = "South Tarawa" }],
            Flag = new()
            {
                Emoji = "🇰🇮",
                UrlPng = "https://flags.restcountries.com/v5/w640/ki.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ki.svg",
            },
            Region = "Oceania",
            Subregion = "Micronesia",
            Population = 136488,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "gil", Name = "Gilbertese" }],
            Currencies = [new() { Code = "AUD", Name = "Australian dollar", Symbol = "$" }, new() { Code = "KID", Name = "Kiribati dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 811, Miles = 313.1 },
            Coordinates = new() { Lat = 1.41666666, Lng = 173 },
            CallingCodes = ["686"],
            Tlds = [".ki"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "I-Kiribati", M = "I-Kiribati" },
                ["fra"] = new() { F = "Kiribatienne", M = "Kiribatien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Kosovo",
                Official = "Republic of Kosovo",
                Alternates = ["Република Косово"],
                Native = new()
                {
                    ["sqi"] = new() { Common = "Kosova", Official = "Republika e Kosovës" },
                    ["srp"] = new() { Common = "Косово", Official = "Република Косово" },
                },
            },
            Codes = new() { Alpha2 = "XK", Alpha3 = "UNK", Ccn3 = "", Cioc = "KOS" },
            Capitals = [new() { Name = "Pristina" }],
            Flag = new()
            {
                Emoji = "🇽🇰",
                UrlPng = "https://flags.restcountries.com/v5/w640/xk.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/xk.svg",
            },
            Region = "Europe",
            Subregion = "Southeast Europe",
            Population = 1576876,
            Languages = [new() { Iso6393 = "sqi", Name = "Albanian" }, new() { Iso6393 = "srp", Name = "Serbian" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["ALB", "MKD", "MNE", "SRB"],
            Landlocked = true,
            Area = new() { Kilometers = 10908, Miles = 4211.6 },
            Coordinates = new() { Lat = 42.666667, Lng = 21.166667 },
            CallingCodes = ["383"],
            Tlds = [".xk"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Kosovar", M = "Kosovar" },
                ["fra"] = new() { F = "Kosovare", M = "Kosovar" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Kuwait",
                Official = "State of Kuwait",
                Alternates = ["Dawlat al-Kuwait"],
                Native = new()
                {
                    ["ara"] = new() { Common = "الكويت", Official = "دولة الكويت" },
                },
            },
            Codes = new() { Alpha2 = "KW", Alpha3 = "KWT", Ccn3 = "414", Cioc = "KUW" },
            Capitals = [new() { Name = "Kuwait City" }],
            Flag = new()
            {
                Emoji = "🇰🇼",
                UrlPng = "https://flags.restcountries.com/v5/w640/kw.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/kw.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 4865298,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "KWD", Name = "Kuwaiti dinar", Symbol = "د.ك" }],
            Borders = ["IRQ", "SAU"],
            Landlocked = false,
            Area = new() { Kilometers = 17818, Miles = 6879.6 },
            Coordinates = new() { Lat = 29.5, Lng = 45.75 },
            CallingCodes = ["965"],
            Tlds = [".kw"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Kuwaiti", M = "Kuwaiti" },
                ["fra"] = new() { F = "Koweïtienne", M = "Koweïtien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Kyrgyzstan",
                Official = "Kyrgyz Republic",
                Alternates = ["Киргизия", "Кыргыз Республикасы", "Kyrgyz Respublikasy"],
                Native = new()
                {
                    ["kir"] = new() { Common = "Кыргызстан", Official = "Кыргыз Республикасы" },
                    ["rus"] = new() { Common = "Киргизия", Official = "Кыргызская Республика" },
                },
            },
            Codes = new() { Alpha2 = "KG", Alpha3 = "KGZ", Ccn3 = "417", Cioc = "KGZ" },
            Capitals = [new() { Name = "Bishkek" }],
            Flag = new()
            {
                Emoji = "🇰🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/kg.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/kg.svg",
            },
            Region = "Asia",
            Subregion = "Central Asia",
            Population = 7343064,
            Languages = [new() { Iso6393 = "kir", Name = "Kyrgyz" }, new() { Iso6393 = "rus", Name = "Russian" }],
            Currencies = [new() { Code = "KGS", Name = "Kyrgyzstani som", Symbol = "с" }],
            Borders = ["CHN", "KAZ", "TJK", "UZB"],
            Landlocked = true,
            Area = new() { Kilometers = 199951, Miles = 77201.5 },
            Coordinates = new() { Lat = 41, Lng = 75 },
            CallingCodes = ["996"],
            Tlds = [".kg"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Kirghiz", M = "Kirghiz" },
                ["fra"] = new() { F = "Kirghize", M = "Kirghize" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Laos",
                Official = "Lao People's Democratic Republic",
                Alternates = ["Lao", "Sathalanalat Paxathipatai Paxaxon Lao"],
                Native = new()
                {
                    ["lao"] = new() { Common = "ສປປລາວ", Official = "ສາທາລະນະ ຊາທິປະໄຕ ຄົນລາວ ຂອງ" },
                },
            },
            Codes = new() { Alpha2 = "LA", Alpha3 = "LAO", Ccn3 = "418", Cioc = "LAO" },
            Capitals = [new() { Name = "Vientiane" }],
            Flag = new()
            {
                Emoji = "🇱🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/la.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/la.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 7873046,
            Languages = [new() { Iso6393 = "lao", Name = "Lao" }],
            Currencies = [new() { Code = "LAK", Name = "Lao kip", Symbol = "₭" }],
            Borders = ["MMR", "KHM", "CHN", "THA", "VNM"],
            Landlocked = true,
            Area = new() { Kilometers = 236800, Miles = 91429 },
            Coordinates = new() { Lat = 18, Lng = 105 },
            CallingCodes = ["856"],
            Tlds = [".la"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Laotian", M = "Laotian" },
                ["fra"] = new() { F = "Laotienne", M = "Laotien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Latvia",
                Official = "Republic of Latvia",
                Alternates = ["Latvijas Republika"],
                Native = new()
                {
                    ["lav"] = new() { Common = "Latvija", Official = "Latvijas Republikas" },
                },
            },
            Codes = new() { Alpha2 = "LV", Alpha3 = "LVA", Ccn3 = "428", Cioc = "LAT" },
            Capitals = [new() { Name = "Riga" }],
            Flag = new()
            {
                Emoji = "🇱🇻",
                UrlPng = "https://flags.restcountries.com/v5/w640/lv.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/lv.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 1847785,
            Languages = [new() { Iso6393 = "lav", Name = "Latvian" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["BLR", "EST", "LTU", "RUS"],
            Landlocked = false,
            Area = new() { Kilometers = 64559, Miles = 24926.4 },
            Coordinates = new() { Lat = 57, Lng = 25 },
            CallingCodes = ["371"],
            Tlds = [".lv"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Latvian", M = "Latvian" },
                ["fra"] = new() { F = "Lettone", M = "Letton" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Lebanon",
                Official = "Lebanese Republic",
                Alternates = ["Al-Jumhūrīyah Al-Libnānīyah"],
                Native = new()
                {
                    ["ara"] = new() { Common = "لبنان", Official = "الجمهورية اللبنانية" },
                    ["fra"] = new() { Common = "Liban", Official = "République libanaise" },
                },
            },
            Codes = new() { Alpha2 = "LB", Alpha3 = "LBN", Ccn3 = "422", Cioc = "LBN" },
            Capitals = [new() { Name = "Beirut" }],
            Flag = new()
            {
                Emoji = "🇱🇧",
                UrlPng = "https://flags.restcountries.com/v5/w640/lb.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/lb.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 5849421,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }, new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "LBP", Name = "Lebanese pound", Symbol = "ل.ل" }],
            Borders = ["ISR", "SYR"],
            Landlocked = false,
            Area = new() { Kilometers = 10452, Miles = 4035.5 },
            Coordinates = new() { Lat = 33.83333333, Lng = 35.83333333 },
            CallingCodes = ["961"],
            Tlds = [".lb"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Lebanese", M = "Lebanese" },
                ["fra"] = new() { F = "Libanaise", M = "Libanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Lesotho",
                Official = "Kingdom of Lesotho",
                Alternates = ["Muso oa Lesotho"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Lesotho", Official = "Kingdom of Lesotho" },
                    ["sot"] = new() { Common = "Lesotho", Official = "Kingdom of Lesotho" },
                },
            },
            Codes = new() { Alpha2 = "LS", Alpha3 = "LSO", Ccn3 = "426", Cioc = "LES" },
            Capitals = [new() { Name = "Maseru" }],
            Flag = new()
            {
                Emoji = "🇱🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/ls.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ls.svg",
            },
            Region = "Africa",
            Subregion = "Southern Africa",
            Population = 2363325,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "sot", Name = "Sotho" }],
            Currencies = [new() { Code = "LSL", Name = "Lesotho loti", Symbol = "L" }, new() { Code = "ZAR", Name = "South African rand", Symbol = "R" }],
            Borders = ["ZAF"],
            Landlocked = true,
            Area = new() { Kilometers = 30355, Miles = 11720.1 },
            Coordinates = new() { Lat = -29.5, Lng = 28.5 },
            CallingCodes = ["266"],
            Tlds = [".ls"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Mosotho", M = "Mosotho" },
                ["fra"] = new() { F = "Lésothienne", M = "Lésothien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Liberia",
                Official = "Republic of Liberia",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Liberia", Official = "Republic of Liberia" },
                },
            },
            Codes = new() { Alpha2 = "LR", Alpha3 = "LBR", Ccn3 = "430", Cioc = "LBR" },
            Capitals = [new() { Name = "Monrovia" }],
            Flag = new()
            {
                Emoji = "🇱🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/lr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/lr.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 5731206,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "LRD", Name = "Liberian dollar", Symbol = "$" }],
            Borders = ["GIN", "CIV", "SLE"],
            Landlocked = false,
            Area = new() { Kilometers = 111369, Miles = 42999.8 },
            Coordinates = new() { Lat = 6.5, Lng = -9.5 },
            CallingCodes = ["231"],
            Tlds = [".lr"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Liberian", M = "Liberian" },
                ["fra"] = new() { F = "Libérienne", M = "Libérien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Libya",
                Official = "State of Libya",
                Alternates = ["Dawlat Libya"],
                Native = new()
                {
                    ["ara"] = new() { Common = "ليبيا", Official = "دولة ليبيا" },
                },
            },
            Codes = new() { Alpha2 = "LY", Alpha3 = "LBY", Ccn3 = "434", Cioc = "LBA" },
            Capitals = [new() { Name = "Tripoli" }],
            Flag = new()
            {
                Emoji = "🇱🇾",
                UrlPng = "https://flags.restcountries.com/v5/w640/ly.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ly.svg",
            },
            Region = "Africa",
            Subregion = "Northern Africa",
            Population = 7458555,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "LYD", Name = "Libyan dinar", Symbol = "ل.د" }],
            Borders = ["DZA", "TCD", "EGY", "NER", "SDN", "TUN"],
            Landlocked = false,
            Area = new() { Kilometers = 1759540, Miles = 679361.9 },
            Coordinates = new() { Lat = 25, Lng = 17 },
            CallingCodes = ["218"],
            Tlds = [".ly"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Libyan", M = "Libyan" },
                ["fra"] = new() { F = "Libyenne", M = "Libyen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Liechtenstein",
                Official = "Principality of Liechtenstein",
                Alternates = ["Fürstentum Liechtenstein"],
                Native = new()
                {
                    ["deu"] = new() { Common = "Liechtenstein", Official = "Fürstentum Liechtenstein" },
                },
            },
            Codes = new() { Alpha2 = "LI", Alpha3 = "LIE", Ccn3 = "438", Cioc = "LIE" },
            Capitals = [new() { Name = "Vaduz" }],
            Flag = new()
            {
                Emoji = "🇱🇮",
                UrlPng = "https://flags.restcountries.com/v5/w640/li.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/li.svg",
            },
            Region = "Europe",
            Subregion = "Western Europe",
            Population = 41024,
            Languages = [new() { Iso6393 = "deu", Name = "German" }],
            Currencies = [new() { Code = "CHF", Name = "Swiss franc", Symbol = "Fr" }],
            Borders = ["AUT", "CHE"],
            Landlocked = true,
            Area = new() { Kilometers = 160, Miles = 61.8 },
            Coordinates = new() { Lat = 47.26666666, Lng = 9.53333333 },
            CallingCodes = ["423"],
            Tlds = [".li"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Liechtensteiner", M = "Liechtensteiner" },
                ["fra"] = new() { F = "Liechtensteinoise", M = "Liechtensteinois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Lithuania",
                Official = "Republic of Lithuania",
                Alternates = ["Lietuvos Respublika"],
                Native = new()
                {
                    ["lit"] = new() { Common = "Lietuva", Official = "Lietuvos Respublikos" },
                },
            },
            Codes = new() { Alpha2 = "LT", Alpha3 = "LTU", Ccn3 = "440", Cioc = "LTU" },
            Capitals = [new() { Name = "Vilnius" }],
            Flag = new()
            {
                Emoji = "🇱🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/lt.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/lt.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 2888774,
            Languages = [new() { Iso6393 = "lit", Name = "Lithuanian" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["BLR", "LVA", "POL", "RUS"],
            Landlocked = false,
            Area = new() { Kilometers = 65300, Miles = 25212.5 },
            Coordinates = new() { Lat = 56, Lng = 24 },
            CallingCodes = ["370"],
            Tlds = [".lt"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Lithuanian", M = "Lithuanian" },
                ["fra"] = new() { F = "Lituanienne", M = "Lituanien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Luxembourg",
                Official = "Grand Duchy of Luxembourg",
                Alternates = ["Grand-Duché de Luxembourg", "Großherzogtum Luxemburg", "Groussherzogtum Lëtzebuerg"],
                Native = new()
                {
                    ["deu"] = new() { Common = "Luxemburg", Official = "Großherzogtum Luxemburg" },
                    ["fra"] = new() { Common = "Luxembourg", Official = "Grand-Duché de Luxembourg" },
                    ["ltz"] = new() { Common = "Lëtzebuerg", Official = "Groussherzogtum Lëtzebuerg" },
                },
            },
            Codes = new() { Alpha2 = "LU", Alpha3 = "LUX", Ccn3 = "442", Cioc = "LUX" },
            Capitals = [new() { Name = "Luxembourg" }],
            Flag = new()
            {
                Emoji = "🇱🇺",
                UrlPng = "https://flags.restcountries.com/v5/w640/lu.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/lu.svg",
            },
            Region = "Europe",
            Subregion = "Western Europe",
            Population = 686970,
            Languages = [new() { Iso6393 = "deu", Name = "German" }, new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "ltz", Name = "Luxembourgish" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["BEL", "FRA", "DEU"],
            Landlocked = true,
            Area = new() { Kilometers = 2586, Miles = 998.5 },
            Coordinates = new() { Lat = 49.75, Lng = 6.16666666 },
            CallingCodes = ["352"],
            Tlds = [".lu"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Luxembourger", M = "Luxembourger" },
                ["fra"] = new() { F = "Luxembourgeoise", M = "Luxembourgeois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Macau",
                Official = "Macao Special Administrative Region of the People's Republic of China",
                Alternates = ["澳门", "Macao", "中華人民共和國澳門特別行政區", "Região Administrativa Especial de Macau da República Popular da China"],
                Native = new()
                {
                    ["por"] = new() { Common = "Macau", Official = "Região Administrativa Especial de Macau da República Popular da China" },
                    ["zho"] = new() { Common = "澳门", Official = "中华人民共和国澳门特别行政区" },
                },
            },
            Codes = new() { Alpha2 = "MO", Alpha3 = "MAC", Ccn3 = "446", Cioc = "" },
            Capitals = [],
            Flag = new()
            {
                Emoji = "🇲🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/mo.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mo.svg",
            },
            Region = "Asia",
            Subregion = "Eastern Asia",
            Population = 685900,
            Languages = [new() { Iso6393 = "por", Name = "Portuguese" }, new() { Iso6393 = "zho", Name = "Chinese" }],
            Currencies = [new() { Code = "MOP", Name = "Macanese pataca", Symbol = "P" }],
            Borders = ["CHN"],
            Landlocked = false,
            Area = new() { Kilometers = 30, Miles = 11.6 },
            Coordinates = new() { Lat = 22.16666666, Lng = 113.55 },
            CallingCodes = ["853"],
            Tlds = [".mo"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Macanese", M = "Macanese" },
                ["fra"] = new() { F = "Macanaise", M = "Macanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Madagascar",
                Official = "Republic of Madagascar",
                Alternates = ["Repoblikan'i Madagasikara", "République de Madagascar"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Madagascar", Official = "République de Madagascar" },
                    ["mlg"] = new() { Common = "Madagasikara", Official = "Repoblikan'i Madagasikara" },
                },
            },
            Codes = new() { Alpha2 = "MG", Alpha3 = "MDG", Ccn3 = "450", Cioc = "MAD" },
            Capitals = [new() { Name = "Antananarivo" }],
            Flag = new()
            {
                Emoji = "🇲🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/mg.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mg.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 32740678,
            Languages = [new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "mlg", Name = "Malagasy" }],
            Currencies = [new() { Code = "MGA", Name = "Malagasy ariary", Symbol = "Ar" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 587041, Miles = 226657.7 },
            Coordinates = new() { Lat = -20, Lng = 47 },
            CallingCodes = ["261"],
            Tlds = [".mg"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Malagasy", M = "Malagasy" },
                ["fra"] = new() { F = "Malgache", M = "Malgache" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Malawi",
                Official = "Republic of Malawi",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Malawi", Official = "Republic of Malawi" },
                    ["nya"] = new() { Common = "Malaŵi", Official = "Chalo cha Malawi, Dziko la Malaŵi" },
                },
            },
            Codes = new() { Alpha2 = "MW", Alpha3 = "MWI", Ccn3 = "454", Cioc = "MAW" },
            Capitals = [new() { Name = "Lilongwe" }],
            Flag = new()
            {
                Emoji = "🇲🇼",
                UrlPng = "https://flags.restcountries.com/v5/w640/mw.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mw.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 22216120,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "nya", Name = "Chewa" }],
            Currencies = [new() { Code = "MWK", Name = "Malawian kwacha", Symbol = "MK" }],
            Borders = ["MOZ", "TZA", "ZMB"],
            Landlocked = true,
            Area = new() { Kilometers = 118484, Miles = 45746.9 },
            Coordinates = new() { Lat = -13.5, Lng = 34 },
            CallingCodes = ["265"],
            Tlds = [".mw"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Malawian", M = "Malawian" },
                ["fra"] = new() { F = "Malawienne", M = "Malawien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Malaysia",
                Official = "Malaysia",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Malaysia", Official = "Malaysia" },
                    ["msa"] = new() { Common = "مليسيا", Official = "مليسيا" },
                },
            },
            Codes = new() { Alpha2 = "MY", Alpha3 = "MYS", Ccn3 = "458", Cioc = "MAS" },
            Capitals = [new() { Name = "Kuala Lumpur" }],
            Flag = new()
            {
                Emoji = "🇲🇾",
                UrlPng = "https://flags.restcountries.com/v5/w640/my.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/my.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 35977838,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "msa", Name = "Malay" }],
            Currencies = [new() { Code = "MYR", Name = "Malaysian ringgit", Symbol = "RM" }],
            Borders = ["BRN", "IDN", "THA"],
            Landlocked = false,
            Area = new() { Kilometers = 330803, Miles = 127723.7 },
            Coordinates = new() { Lat = 2.5, Lng = 112.5 },
            CallingCodes = ["60"],
            Tlds = [".my"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Malaysian", M = "Malaysian" },
                ["fra"] = new() { F = "Malaisienne", M = "Malaisien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Maldives",
                Official = "Republic of the Maldives",
                Alternates = ["Maldive Islands", "Dhivehi Raajjeyge Jumhooriyya"],
                Native = new()
                {
                    ["div"] = new() { Common = "ދިވެހިރާއްޖޭގެ", Official = "ދިވެހިރާއްޖޭގެ ޖުމްހޫރިއްޔާ" },
                },
            },
            Codes = new() { Alpha2 = "MV", Alpha3 = "MDV", Ccn3 = "462", Cioc = "MDV" },
            Capitals = [new() { Name = "Malé" }],
            Flag = new()
            {
                Emoji = "🇲🇻",
                UrlPng = "https://flags.restcountries.com/v5/w640/mv.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mv.svg",
            },
            Region = "Asia",
            Subregion = "Southern Asia",
            Population = 529676,
            Languages = [new() { Iso6393 = "div", Name = "Maldivian" }],
            Currencies = [new() { Code = "MVR", Name = "Maldivian rufiyaa", Symbol = ".ރ" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 300, Miles = 115.8 },
            Coordinates = new() { Lat = 3.25, Lng = 73 },
            CallingCodes = ["960"],
            Tlds = [".mv"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Maldivan", M = "Maldivan" },
                ["fra"] = new() { F = "Maldivienne", M = "Maldivien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Mali",
                Official = "Republic of Mali",
                Alternates = ["République du Mali"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Mali", Official = "République du Mali" },
                },
            },
            Codes = new() { Alpha2 = "ML", Alpha3 = "MLI", Ccn3 = "466", Cioc = "MLI" },
            Capitals = [new() { Name = "Bamako" }],
            Flag = new()
            {
                Emoji = "🇲🇱",
                UrlPng = "https://flags.restcountries.com/v5/w640/ml.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ml.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 25198821,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XOF", Name = "West African CFA franc", Symbol = "Fr" }],
            Borders = ["DZA", "BFA", "GIN", "CIV", "MRT", "NER", "SEN"],
            Landlocked = true,
            Area = new() { Kilometers = 1240192, Miles = 478840.6 },
            Coordinates = new() { Lat = 17, Lng = -4 },
            CallingCodes = ["223"],
            Tlds = [".ml"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Malian", M = "Malian" },
                ["fra"] = new() { F = "Malienne", M = "Malien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Malta",
                Official = "Republic of Malta",
                Alternates = ["Repubblika ta' Malta"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Malta", Official = "Republic of Malta" },
                    ["mlt"] = new() { Common = "Malta", Official = "Repubblika ta ' Malta" },
                },
            },
            Codes = new() { Alpha2 = "MT", Alpha3 = "MLT", Ccn3 = "470", Cioc = "MLT" },
            Capitals = [new() { Name = "Valletta" }],
            Flag = new()
            {
                Emoji = "🇲🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/mt.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mt.svg",
            },
            Region = "Europe",
            Subregion = "Southern Europe",
            Population = 579704,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "mlt", Name = "Maltese" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 316, Miles = 122 },
            Coordinates = new() { Lat = 35.83333333, Lng = 14.58333333 },
            CallingCodes = ["356"],
            Tlds = [".mt"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Maltese", M = "Maltese" },
                ["fra"] = new() { F = "Maltaise", M = "Maltais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Marshall Islands",
                Official = "Republic of the Marshall Islands",
                Alternates = ["Aolepān Aorōkin M̧ajeļ"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Marshall Islands", Official = "Republic of the Marshall Islands" },
                    ["mah"] = new() { Common = "M̧ajeļ", Official = "Republic of the Marshall Islands" },
                },
            },
            Codes = new() { Alpha2 = "MH", Alpha3 = "MHL", Ccn3 = "584", Cioc = "MHL" },
            Capitals = [new() { Name = "Majuro" }],
            Flag = new()
            {
                Emoji = "🇲🇭",
                UrlPng = "https://flags.restcountries.com/v5/w640/mh.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mh.svg",
            },
            Region = "Oceania",
            Subregion = "Micronesia",
            Population = 36282,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "mah", Name = "Marshallese" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 181, Miles = 69.9 },
            Coordinates = new() { Lat = 9, Lng = 168 },
            CallingCodes = ["692"],
            Tlds = [".mh"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Marshallese", M = "Marshallese" },
                ["fra"] = new() { F = "Marshallaise", M = "Marshallais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Martinique",
                Official = "Martinique",
                Alternates = [],
                Native = new()
                {
                    ["fra"] = new() { Common = "Martinique", Official = "Martinique" },
                },
            },
            Codes = new() { Alpha2 = "MQ", Alpha3 = "MTQ", Ccn3 = "474", Cioc = "" },
            Capitals = [new() { Name = "Fort-de-France" }],
            Flag = new()
            {
                Emoji = "🇲🇶",
                UrlPng = "https://flags.restcountries.com/v5/w640/mq.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mq.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 350000,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 1128, Miles = 435.5 },
            Coordinates = new() { Lat = 14.666667, Lng = -61 },
            CallingCodes = ["596"],
            Tlds = [".mq"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Martinican", M = "Martinican" },
                ["fra"] = new() { F = "Martiniquaise", M = "Martiniquais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Mauritania",
                Official = "Islamic Republic of Mauritania",
                Alternates = ["al-Jumhūriyyah al-ʾIslāmiyyah al-Mūrītāniyyah"],
                Native = new()
                {
                    ["ara"] = new() { Common = "موريتانيا", Official = "الجمهورية الإسلامية الموريتانية" },
                },
            },
            Codes = new() { Alpha2 = "MR", Alpha3 = "MRT", Ccn3 = "478", Cioc = "MTN" },
            Capitals = [new() { Name = "Nouakchott" }],
            Flag = new()
            {
                Emoji = "🇲🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/mr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mr.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 5315065,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "MRU", Name = "Mauritanian ouguiya", Symbol = "UM" }],
            Borders = ["DZA", "MLI", "SEN", "ESH"],
            Landlocked = false,
            Area = new() { Kilometers = 1030700, Miles = 397955.3 },
            Coordinates = new() { Lat = 20, Lng = -12 },
            CallingCodes = ["222"],
            Tlds = [".mr"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Mauritanian", M = "Mauritanian" },
                ["fra"] = new() { F = "Mauritanienne", M = "Mauritanien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Mauritius",
                Official = "Republic of Mauritius",
                Alternates = ["République de Maurice"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Mauritius", Official = "Republic of Mauritius" },
                    ["fra"] = new() { Common = "Maurice", Official = "République de Maurice" },
                    ["mfe"] = new() { Common = "Moris", Official = "Republik Moris" },
                },
            },
            Codes = new() { Alpha2 = "MU", Alpha3 = "MUS", Ccn3 = "480", Cioc = "MRI" },
            Capitals = [new() { Name = "Port Louis" }],
            Flag = new()
            {
                Emoji = "🇲🇺",
                UrlPng = "https://flags.restcountries.com/v5/w640/mu.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mu.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 1243741,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "mfe", Name = "Mauritian Creole" }],
            Currencies = [new() { Code = "MUR", Name = "Mauritian rupee", Symbol = "₨" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 2040, Miles = 787.6 },
            Coordinates = new() { Lat = -20.28333333, Lng = 57.55 },
            CallingCodes = ["230"],
            Tlds = [".mu"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Mauritian", M = "Mauritian" },
                ["fra"] = new() { F = "Mauricienne", M = "Mauricien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Mayotte",
                Official = "Department of Mayotte",
                Alternates = ["Département de Mayotte"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Mayotte", Official = "Département de Mayotte" },
                },
            },
            Codes = new() { Alpha2 = "YT", Alpha3 = "MYT", Ccn3 = "175", Cioc = "" },
            Capitals = [new() { Name = "Mamoudzou" }],
            Flag = new()
            {
                Emoji = "🇾🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/yt.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/yt.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 320000,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 374, Miles = 144.4 },
            Coordinates = new() { Lat = -12.83333333, Lng = 45.16666666 },
            CallingCodes = ["262"],
            Tlds = [".yt"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Mahoran", M = "Mahoran" },
                ["fra"] = new() { F = "Mahoraise", M = "Mahorais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Mexico",
                Official = "United Mexican States",
                Alternates = ["Mexicanos", "Estados Unidos Mexicanos"],
                Native = new()
                {
                    ["spa"] = new() { Common = "México", Official = "Estados Unidos Mexicanos" },
                },
            },
            Codes = new() { Alpha2 = "MX", Alpha3 = "MEX", Ccn3 = "484", Cioc = "MEX" },
            Capitals = [new() { Name = "Mexico City" }],
            Flag = new()
            {
                Emoji = "🇲🇽",
                UrlPng = "https://flags.restcountries.com/v5/w640/mx.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mx.svg",
            },
            Region = "Americas",
            Subregion = "North America",
            Population = 131946900,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "MXN", Name = "Mexican peso", Symbol = "$" }],
            Borders = ["BLZ", "GTM", "USA"],
            Landlocked = false,
            Area = new() { Kilometers = 1964375, Miles = 758449.1 },
            Coordinates = new() { Lat = 23, Lng = -102 },
            CallingCodes = ["52"],
            Tlds = [".mx"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Mexican", M = "Mexican" },
                ["fra"] = new() { F = "Mexicaine", M = "Mexicain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Micronesia",
                Official = "Federated States of Micronesia",
                Alternates = ["Micronesia, Federated States of"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Micronesia", Official = "Federated States of Micronesia" },
                },
            },
            Codes = new() { Alpha2 = "FM", Alpha3 = "FSM", Ccn3 = "583", Cioc = "FSM" },
            Capitals = [new() { Name = "Palikir" }],
            Flag = new()
            {
                Emoji = "🇫🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/fm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/fm.svg",
            },
            Region = "Oceania",
            Subregion = "Micronesia",
            Population = 113683,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 702, Miles = 271 },
            Coordinates = new() { Lat = 6.91666666, Lng = 158.25 },
            CallingCodes = ["691"],
            Tlds = [".fm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Micronesian", M = "Micronesian" },
                ["fra"] = new() { F = "Micronésienne", M = "Micronésien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Moldova",
                Official = "Republic of Moldova",
                Alternates = ["Moldova, Republic of", "Republica Moldova"],
                Native = new()
                {
                    ["ron"] = new() { Common = "Moldova", Official = "Republica Moldova" },
                },
            },
            Codes = new() { Alpha2 = "MD", Alpha3 = "MDA", Ccn3 = "498", Cioc = "MDA" },
            Capitals = [new() { Name = "Chișinău" }],
            Flag = new()
            {
                Emoji = "🇲🇩",
                UrlPng = "https://flags.restcountries.com/v5/w640/md.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/md.svg",
            },
            Region = "Europe",
            Subregion = "Eastern Europe",
            Population = 2360527,
            Languages = [new() { Iso6393 = "ron", Name = "Moldavian" }],
            Currencies = [new() { Code = "MDL", Name = "Moldovan leu", Symbol = "L" }],
            Borders = ["ROU", "UKR"],
            Landlocked = true,
            Area = new() { Kilometers = 33846, Miles = 13068 },
            Coordinates = new() { Lat = 47, Lng = 29 },
            CallingCodes = ["373"],
            Tlds = [".md"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Moldovan", M = "Moldovan" },
                ["fra"] = new() { F = "Moldave", M = "Moldave" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Monaco",
                Official = "Principality of Monaco",
                Alternates = ["Principauté de Monaco"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Monaco", Official = "Principauté de Monaco" },
                },
            },
            Codes = new() { Alpha2 = "MC", Alpha3 = "MCO", Ccn3 = "492", Cioc = "MON" },
            Capitals = [new() { Name = "Monaco" }],
            Flag = new()
            {
                Emoji = "🇲🇨",
                UrlPng = "https://flags.restcountries.com/v5/w640/mc.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mc.svg",
            },
            Region = "Europe",
            Subregion = "Western Europe",
            Population = 38341,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["FRA"],
            Landlocked = false,
            Area = new() { Kilometers = 2.02, Miles = 0.8 },
            Coordinates = new() { Lat = 43.73333333, Lng = 7.4 },
            CallingCodes = ["377"],
            Tlds = [".mc"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Monegasque", M = "Monegasque" },
                ["fra"] = new() { F = "Monégasque", M = "Monégasque" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Mongolia",
                Official = "Mongolia",
                Alternates = [],
                Native = new()
                {
                    ["mon"] = new() { Common = "Монгол улс", Official = "Монгол улс" },
                },
            },
            Codes = new() { Alpha2 = "MN", Alpha3 = "MNG", Ccn3 = "496", Cioc = "MGL" },
            Capitals = [new() { Name = "Ulan Bator" }],
            Flag = new()
            {
                Emoji = "🇲🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/mn.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mn.svg",
            },
            Region = "Asia",
            Subregion = "Eastern Asia",
            Population = 3568978,
            Languages = [new() { Iso6393 = "mon", Name = "Mongolian" }],
            Currencies = [new() { Code = "MNT", Name = "Mongolian tögrög", Symbol = "₮" }],
            Borders = ["CHN", "RUS"],
            Landlocked = true,
            Area = new() { Kilometers = 1564110, Miles = 603906 },
            Coordinates = new() { Lat = 46, Lng = 105 },
            CallingCodes = ["976"],
            Tlds = [".mn"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Mongolian", M = "Mongolian" },
                ["fra"] = new() { F = "Mongole", M = "Mongol" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Montenegro",
                Official = "Montenegro",
                Alternates = ["Crna Gora"],
                Native = new()
                {
                    ["cnr"] = new() { Common = "Црна Гора", Official = "Црна Гора" },
                },
            },
            Codes = new() { Alpha2 = "ME", Alpha3 = "MNE", Ccn3 = "499", Cioc = "MNE" },
            Capitals = [new() { Name = "Podgorica" }],
            Flag = new()
            {
                Emoji = "🇲🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/me.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/me.svg",
            },
            Region = "Europe",
            Subregion = "Southeast Europe",
            Population = 623129,
            Languages = [new() { Iso6393 = "cnr", Name = "Montenegrin" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["ALB", "BIH", "HRV", "UNK", "SRB"],
            Landlocked = false,
            Area = new() { Kilometers = 13812, Miles = 5332.8 },
            Coordinates = new() { Lat = 42.5, Lng = 19.3 },
            CallingCodes = ["382"],
            Tlds = [".me"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Montenegrin", M = "Montenegrin" },
                ["fra"] = new() { F = "Monténégrine", M = "Monténégrin" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Montserrat",
                Official = "Montserrat",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Montserrat", Official = "Montserrat" },
                },
            },
            Codes = new() { Alpha2 = "MS", Alpha3 = "MSR", Ccn3 = "500", Cioc = "" },
            Capitals = [new() { Name = "Plymouth" }],
            Flag = new()
            {
                Emoji = "🇲🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/ms.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ms.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 4390,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "XCD", Name = "Eastern Caribbean dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 102, Miles = 39.4 },
            Coordinates = new() { Lat = 16.75, Lng = -62.2 },
            CallingCodes = ["1664"],
            Tlds = [".ms"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Montserratian", M = "Montserratian" },
                ["fra"] = new() { F = "Montserratienne", M = "Montserratien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Morocco",
                Official = "Kingdom of Morocco",
                Alternates = ["Al-Mamlakah al-Maġribiyah"],
                Native = new()
                {
                    ["ara"] = new() { Common = "المغرب", Official = "المملكة المغربية" },
                    ["ber"] = new() { Common = "ⵍⵎⴰⵖⵔⵉⴱ", Official = "ⵜⴰⴳⵍⴷⵉⵜ ⵏ ⵍⵎⵖⵔⵉⴱ" },
                },
            },
            Codes = new() { Alpha2 = "MA", Alpha3 = "MAR", Ccn3 = "504", Cioc = "MAR" },
            Capitals = [new() { Name = "Rabat" }],
            Flag = new()
            {
                Emoji = "🇲🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/ma.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ma.svg",
            },
            Region = "Africa",
            Subregion = "Northern Africa",
            Population = 38430770,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }, new() { Iso6393 = "ber", Name = "Berber" }],
            Currencies = [new() { Code = "MAD", Name = "Moroccan dirham", Symbol = "د.م." }],
            Borders = ["DZA", "ESH", "ESP"],
            Landlocked = false,
            Area = new() { Kilometers = 446550, Miles = 172413.8 },
            Coordinates = new() { Lat = 32, Lng = -5 },
            CallingCodes = ["212"],
            Tlds = [".ma", "المغرب."],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Moroccan", M = "Moroccan" },
                ["fra"] = new() { F = "Marocaine", M = "Marocain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Mozambique",
                Official = "Republic of Mozambique",
                Alternates = ["República de Moçambique"],
                Native = new()
                {
                    ["por"] = new() { Common = "Moçambique", Official = "República de Moçambique" },
                },
            },
            Codes = new() { Alpha2 = "MZ", Alpha3 = "MOZ", Ccn3 = "508", Cioc = "MOZ" },
            Capitals = [new() { Name = "Maputo" }],
            Flag = new()
            {
                Emoji = "🇲🇿",
                UrlPng = "https://flags.restcountries.com/v5/w640/mz.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mz.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 35631653,
            Languages = [new() { Iso6393 = "por", Name = "Portuguese" }],
            Currencies = [new() { Code = "MZN", Name = "Mozambican metical", Symbol = "MT" }],
            Borders = ["MWI", "ZAF", "SWZ", "TZA", "ZMB", "ZWE"],
            Landlocked = false,
            Area = new() { Kilometers = 801590, Miles = 309495.5 },
            Coordinates = new() { Lat = -18.25, Lng = 35 },
            CallingCodes = ["258"],
            Tlds = [".mz"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Mozambican", M = "Mozambican" },
                ["fra"] = new() { F = "Mozambicaine", M = "Mozambicain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Myanmar",
                Official = "Republic of the Union of Myanmar",
                Alternates = ["Burma", "Pyidaunzu Thanmăda Myăma Nainngandaw"],
                Native = new()
                {
                    ["mya"] = new() { Common = "မြန်မာ", Official = "ပြည်ထောင်စု သမ္မတ မြန်မာနိုင်ငံတော်" },
                },
            },
            Codes = new() { Alpha2 = "MM", Alpha3 = "MMR", Ccn3 = "104", Cioc = "MYA" },
            Capitals = [new() { Name = "Naypyidaw" }],
            Flag = new()
            {
                Emoji = "🇲🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/mm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mm.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 54850648,
            Languages = [new() { Iso6393 = "mya", Name = "Burmese" }],
            Currencies = [new() { Code = "MMK", Name = "Burmese kyat", Symbol = "Ks" }],
            Borders = ["BGD", "CHN", "IND", "LAO", "THA"],
            Landlocked = false,
            Area = new() { Kilometers = 676578, Miles = 261228.1 },
            Coordinates = new() { Lat = 22, Lng = 98 },
            CallingCodes = ["95"],
            Tlds = [".mm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Burmese", M = "Burmese" },
                ["fra"] = new() { F = "Birmane", M = "Birman" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Namibia",
                Official = "Republic of Namibia",
                Alternates = ["Namibië"],
                Native = new()
                {
                    ["afr"] = new() { Common = "Namibië", Official = "Republiek van Namibië" },
                    ["deu"] = new() { Common = "Namibia", Official = "Republik Namibia" },
                    ["eng"] = new() { Common = "Namibia", Official = "Republic of Namibia" },
                    ["her"] = new() { Common = "Namibia", Official = "Republic of Namibia" },
                    ["hgm"] = new() { Common = "Namibia", Official = "Republic of Namibia" },
                    ["kwn"] = new() { Common = "Namibia", Official = "Republic of Namibia" },
                    ["loz"] = new() { Common = "Namibia", Official = "Republic of Namibia" },
                    ["ndo"] = new() { Common = "Namibia", Official = "Republic of Namibia" },
                    ["tsn"] = new() { Common = "Namibia", Official = "Lefatshe la Namibia" },
                },
            },
            Codes = new() { Alpha2 = "NA", Alpha3 = "NAM", Ccn3 = "516", Cioc = "NAM" },
            Capitals = [new() { Name = "Windhoek" }],
            Flag = new()
            {
                Emoji = "🇳🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/na.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/na.svg",
            },
            Region = "Africa",
            Subregion = "Southern Africa",
            Population = 3092816,
            Languages = [new() { Iso6393 = "afr", Name = "Afrikaans" }, new() { Iso6393 = "deu", Name = "German" }, new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "her", Name = "Herero" }, new() { Iso6393 = "hgm", Name = "Khoekhoe" }, new() { Iso6393 = "kwn", Name = "Kwangali" }, new() { Iso6393 = "loz", Name = "Lozi" }, new() { Iso6393 = "ndo", Name = "Ndonga" }, new() { Iso6393 = "tsn", Name = "Tswana" }],
            Currencies = [new() { Code = "NAD", Name = "Namibian dollar", Symbol = "$" }, new() { Code = "ZAR", Name = "South African rand", Symbol = "R" }],
            Borders = ["AGO", "BWA", "ZAF", "ZMB"],
            Landlocked = false,
            Area = new() { Kilometers = 825615, Miles = 318771.6 },
            Coordinates = new() { Lat = -22, Lng = 17 },
            CallingCodes = ["264"],
            Tlds = [".na"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Namibian", M = "Namibian" },
                ["fra"] = new() { F = "Namibienne", M = "Namibien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Nauru",
                Official = "Republic of Nauru",
                Alternates = ["Naoero", "Pleasant Island", "Ripublik Naoero"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Nauru", Official = "Republic of Nauru" },
                    ["nau"] = new() { Common = "Nauru", Official = "Republic of Nauru" },
                },
            },
            Codes = new() { Alpha2 = "NR", Alpha3 = "NRU", Ccn3 = "520", Cioc = "NRU" },
            Capitals = [new() { Name = "Yaren" }],
            Flag = new()
            {
                Emoji = "🇳🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/nr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/nr.svg",
            },
            Region = "Oceania",
            Subregion = "Micronesia",
            Population = 12025,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "nau", Name = "Nauru" }],
            Currencies = [new() { Code = "AUD", Name = "Australian dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 21, Miles = 8.1 },
            Coordinates = new() { Lat = -0.53333333, Lng = 166.91666666 },
            CallingCodes = ["674"],
            Tlds = [".nr"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Nauruan", M = "Nauruan" },
                ["fra"] = new() { F = "Nauruane", M = "Nauruan" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Nepal",
                Official = "Federal Democratic Republic of Nepal",
                Alternates = ["Loktāntrik Ganatantra Nepāl"],
                Native = new()
                {
                    ["nep"] = new() { Common = "नेपाल", Official = "नेपाल संघीय लोकतान्त्रिक गणतन्त्र" },
                },
            },
            Codes = new() { Alpha2 = "NP", Alpha3 = "NPL", Ccn3 = "524", Cioc = "NEP" },
            Capitals = [new() { Name = "Kathmandu" }],
            Flag = new()
            {
                Emoji = "🇳🇵",
                UrlPng = "https://flags.restcountries.com/v5/w640/np.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/np.svg",
            },
            Region = "Asia",
            Subregion = "Southern Asia",
            Population = 29618118,
            Languages = [new() { Iso6393 = "nep", Name = "Nepali" }],
            Currencies = [new() { Code = "NPR", Name = "Nepalese rupee", Symbol = "₨" }],
            Borders = ["CHN", "IND"],
            Landlocked = true,
            Area = new() { Kilometers = 147181, Miles = 56826.9 },
            Coordinates = new() { Lat = 28, Lng = 84 },
            CallingCodes = ["977"],
            Tlds = [".np"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Nepalese", M = "Nepalese" },
                ["fra"] = new() { F = "Népalaise", M = "Népalais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Netherlands",
                Official = "Kingdom of the Netherlands",
                Alternates = ["Holland", "Nederland", "The Netherlands"],
                Native = new()
                {
                    ["nld"] = new() { Common = "Nederland", Official = "Koninkrijk der Nederlanden" },
                },
            },
            Codes = new() { Alpha2 = "NL", Alpha3 = "NLD", Ccn3 = "528", Cioc = "NED" },
            Capitals = [new() { Name = "Amsterdam" }],
            Flag = new()
            {
                Emoji = "🇳🇱",
                UrlPng = "https://flags.restcountries.com/v5/w640/nl.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/nl.svg",
            },
            Region = "Europe",
            Subregion = "Western Europe",
            Population = 18087633,
            Languages = [new() { Iso6393 = "nld", Name = "Dutch" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["BEL", "DEU"],
            Landlocked = false,
            Area = new() { Kilometers = 41850, Miles = 16158.4 },
            Coordinates = new() { Lat = 52.5, Lng = 5.75 },
            CallingCodes = ["31"],
            Tlds = [".nl"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Dutch", M = "Dutch" },
                ["fra"] = new() { F = "Néerlandaise", M = "Néerlandais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "New Caledonia",
                Official = "New Caledonia",
                Alternates = [],
                Native = new()
                {
                    ["fra"] = new() { Common = "Nouvelle-Calédonie", Official = "Nouvelle-Calédonie" },
                },
            },
            Codes = new() { Alpha2 = "NC", Alpha3 = "NCL", Ccn3 = "540", Cioc = "" },
            Capitals = [new() { Name = "Nouméa" }],
            Flag = new()
            {
                Emoji = "🇳🇨",
                UrlPng = "https://flags.restcountries.com/v5/w640/nc.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/nc.svg",
            },
            Region = "Oceania",
            Subregion = "Melanesia",
            Population = 295333,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XPF", Name = "CFP franc", Symbol = "₣" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 18575, Miles = 7171.8 },
            Coordinates = new() { Lat = -21.5, Lng = 165.5 },
            CallingCodes = ["687"],
            Tlds = [".nc"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "New Caledonian", M = "New Caledonian" },
                ["fra"] = new() { F = "Néo-Calédonienne", M = "Néo-Calédonien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "New Zealand",
                Official = "New Zealand",
                Alternates = ["Aotearoa"],
                Native = new()
                {
                    ["eng"] = new() { Common = "New Zealand", Official = "New Zealand" },
                    ["mri"] = new() { Common = "Aotearoa", Official = "Aotearoa" },
                    ["nzs"] = new() { Common = "New Zealand", Official = "New Zealand" },
                },
            },
            Codes = new() { Alpha2 = "NZ", Alpha3 = "NZL", Ccn3 = "554", Cioc = "NZL" },
            Capitals = [new() { Name = "Wellington" }],
            Flag = new()
            {
                Emoji = "🇳🇿",
                UrlPng = "https://flags.restcountries.com/v5/w640/nz.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/nz.svg",
            },
            Region = "Oceania",
            Subregion = "Australia and New Zealand",
            Population = 5324700,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "mri", Name = "Māori" }, new() { Iso6393 = "nzs", Name = "New Zealand Sign Language" }],
            Currencies = [new() { Code = "NZD", Name = "New Zealand dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 270467, Miles = 104427.8 },
            Coordinates = new() { Lat = -41, Lng = 174 },
            CallingCodes = ["64"],
            Tlds = [".nz"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "New Zealander", M = "New Zealander" },
                ["fra"] = new() { F = "Neo-Zélandaise", M = "Neo-Zélandais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Nicaragua",
                Official = "Republic of Nicaragua",
                Alternates = ["República de Nicaragua"],
                Native = new()
                {
                    ["spa"] = new() { Common = "Nicaragua", Official = "República de Nicaragua" },
                },
            },
            Codes = new() { Alpha2 = "NI", Alpha3 = "NIC", Ccn3 = "558", Cioc = "NCA" },
            Capitals = [new() { Name = "Managua" }],
            Flag = new()
            {
                Emoji = "🇳🇮",
                UrlPng = "https://flags.restcountries.com/v5/w640/ni.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ni.svg",
            },
            Region = "Americas",
            Subregion = "Central America",
            Population = 7007502,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "NIO", Name = "Nicaraguan córdoba", Symbol = "C$" }],
            Borders = ["CRI", "HND"],
            Landlocked = false,
            Area = new() { Kilometers = 130373, Miles = 50337.3 },
            Coordinates = new() { Lat = 13, Lng = -85 },
            CallingCodes = ["505"],
            Tlds = [".ni"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Nicaraguan", M = "Nicaraguan" },
                ["fra"] = new() { F = "Nicaraguayenne", M = "Nicaraguayen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Niger",
                Official = "Republic of Niger",
                Alternates = ["Nijar"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Niger", Official = "République du Niger" },
                },
            },
            Codes = new() { Alpha2 = "NE", Alpha3 = "NER", Ccn3 = "562", Cioc = "NIG" },
            Capitals = [new() { Name = "Niamey" }],
            Flag = new()
            {
                Emoji = "🇳🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/ne.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ne.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 27917831,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XOF", Name = "West African CFA franc", Symbol = "Fr" }],
            Borders = ["DZA", "BEN", "BFA", "TCD", "LBY", "MLI", "NGA"],
            Landlocked = true,
            Area = new() { Kilometers = 1267000, Miles = 489191.2 },
            Coordinates = new() { Lat = 16, Lng = 8 },
            CallingCodes = ["227"],
            Tlds = [".ne"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Nigerien", M = "Nigerien" },
                ["fra"] = new() { F = "Nigérienne", M = "Nigérien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Nigeria",
                Official = "Federal Republic of Nigeria",
                Alternates = ["Nijeriya", "Naíjíríà"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Nigeria", Official = "Federal Republic of Nigeria" },
                },
            },
            Codes = new() { Alpha2 = "NG", Alpha3 = "NGA", Ccn3 = "566", Cioc = "NGR" },
            Capitals = [new() { Name = "Abuja" }],
            Flag = new()
            {
                Emoji = "🇳🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/ng.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ng.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 237527782,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "NGN", Name = "Nigerian naira", Symbol = "₦" }],
            Borders = ["BEN", "CMR", "TCD", "NER"],
            Landlocked = false,
            Area = new() { Kilometers = 923768, Miles = 356668.7 },
            Coordinates = new() { Lat = 10, Lng = 8 },
            CallingCodes = ["234"],
            Tlds = [".ng"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Nigerian", M = "Nigerian" },
                ["fra"] = new() { F = "Nigériane", M = "Nigérian" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Niue",
                Official = "Niue",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Niue", Official = "Niue" },
                    ["niu"] = new() { Common = "Niuē", Official = "Niuē" },
                },
            },
            Codes = new() { Alpha2 = "NU", Alpha3 = "NIU", Ccn3 = "570", Cioc = "" },
            Capitals = [new() { Name = "Alofi" }],
            Flag = new()
            {
                Emoji = "🇳🇺",
                UrlPng = "https://flags.restcountries.com/v5/w640/nu.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/nu.svg",
            },
            Region = "Oceania",
            Subregion = "Polynesia",
            Population = 1681,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "niu", Name = "Niuean" }],
            Currencies = [new() { Code = "NZD", Name = "New Zealand dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 260, Miles = 100.4 },
            Coordinates = new() { Lat = -19.03333333, Lng = -169.86666666 },
            CallingCodes = ["683"],
            Tlds = [".nu"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Niuean", M = "Niuean" },
                ["fra"] = new() { F = "Niuéenne", M = "Niuéen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Norfolk Island",
                Official = "Territory of Norfolk Island",
                Alternates = ["Teratri of Norf'k Ailen"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Norfolk Island", Official = "Territory of Norfolk Island" },
                    ["pih"] = new() { Common = "Norf'k Ailen", Official = "Teratri of Norf'k Ailen" },
                },
            },
            Codes = new() { Alpha2 = "NF", Alpha3 = "NFK", Ccn3 = "574", Cioc = "" },
            Capitals = [new() { Name = "Kingston" }],
            Flag = new()
            {
                Emoji = "🇳🇫",
                UrlPng = "https://flags.restcountries.com/v5/w640/nf.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/nf.svg",
            },
            Region = "Oceania",
            Subregion = "Australia and New Zealand",
            Population = 2188,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "pih", Name = "Norfuk" }],
            Currencies = [new() { Code = "AUD", Name = "Australian dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 36, Miles = 13.9 },
            Coordinates = new() { Lat = -29.03333333, Lng = 167.95 },
            CallingCodes = ["672"],
            Tlds = [".nf"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Norfolk Islander", M = "Norfolk Islander" },
                ["fra"] = new() { F = "Norfolkaise", M = "Norfolkais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "North Korea",
                Official = "Democratic People's Republic of Korea",
                Alternates = ["DPRK", "조선민주주의인민공화국", "Chosŏn Minjujuŭi Inmin Konghwaguk", "Korea, Democratic People's Republic of", "북한", "북조선"],
                Native = new()
                {
                    ["kor"] = new() { Common = "조선", Official = "조선민주주의인민공화국" },
                },
            },
            Codes = new() { Alpha2 = "KP", Alpha3 = "PRK", Ccn3 = "408", Cioc = "PRK" },
            Capitals = [new() { Name = "Pyongyang" }],
            Flag = new()
            {
                Emoji = "🇰🇵",
                UrlPng = "https://flags.restcountries.com/v5/w640/kp.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/kp.svg",
            },
            Region = "Asia",
            Subregion = "Eastern Asia",
            Population = 26571036,
            Languages = [new() { Iso6393 = "kor", Name = "Korean" }],
            Currencies = [new() { Code = "KPW", Name = "North Korean won", Symbol = "₩" }],
            Borders = ["CHN", "KOR", "RUS"],
            Landlocked = false,
            Area = new() { Kilometers = 120538, Miles = 46540 },
            Coordinates = new() { Lat = 40, Lng = 127 },
            CallingCodes = ["850"],
            Tlds = [".kp"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "North Korean", M = "North Korean" },
                ["fra"] = new() { F = "Nord-coréenne", M = "Nord-coréen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "North Macedonia",
                Official = "Republic of North Macedonia",
                Alternates = ["The former Yugoslav Republic of Macedonia", "Macedonia, The Former Yugoslav Republic of", "Република Северна Македонија", "Macedonia"],
                Native = new()
                {
                    ["mkd"] = new() { Common = "Македонија", Official = "Република Северна Македонија" },
                },
            },
            Codes = new() { Alpha2 = "MK", Alpha3 = "MKD", Ccn3 = "807", Cioc = "MKD" },
            Capitals = [new() { Name = "Skopje" }],
            Flag = new()
            {
                Emoji = "🇲🇰",
                UrlPng = "https://flags.restcountries.com/v5/w640/mk.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mk.svg",
            },
            Region = "Europe",
            Subregion = "Southeast Europe",
            Population = 1820909,
            Languages = [new() { Iso6393 = "mkd", Name = "Macedonian" }],
            Currencies = [new() { Code = "MKD", Name = "denar", Symbol = "den" }],
            Borders = ["ALB", "BGR", "GRC", "UNK", "SRB"],
            Landlocked = true,
            Area = new() { Kilometers = 25713, Miles = 9927.8 },
            Coordinates = new() { Lat = 41.83333333, Lng = 22 },
            CallingCodes = ["389"],
            Tlds = [".mk"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Macedonian", M = "Macedonian" },
                ["fra"] = new() { F = "Macédonienne", M = "Macédonien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Northern Mariana Islands",
                Official = "Commonwealth of the Northern Mariana Islands",
                Alternates = ["Sankattan Siha Na Islas Mariånas"],
                Native = new()
                {
                    ["cal"] = new() { Common = "Northern Mariana Islands", Official = "Commonwealth of the Northern Mariana Islands" },
                    ["cha"] = new() { Common = "Na Islas Mariånas", Official = "Sankattan Siha Na Islas Mariånas" },
                    ["eng"] = new() { Common = "Northern Mariana Islands", Official = "Commonwealth of the Northern Mariana Islands" },
                },
            },
            Codes = new() { Alpha2 = "MP", Alpha3 = "MNP", Ccn3 = "580", Cioc = "" },
            Capitals = [new() { Name = "Saipan" }],
            Flag = new()
            {
                Emoji = "🇲🇵",
                UrlPng = "https://flags.restcountries.com/v5/w640/mp.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mp.svg",
            },
            Region = "Oceania",
            Subregion = "Micronesia",
            Population = 43541,
            Languages = [new() { Iso6393 = "cal", Name = "Carolinian" }, new() { Iso6393 = "cha", Name = "Chamorro" }, new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 464, Miles = 179.2 },
            Coordinates = new() { Lat = 15.2, Lng = 145.75 },
            CallingCodes = ["1670"],
            Tlds = [".mp"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "American", M = "American" },
                ["fra"] = new() { F = "Américaine", M = "Américan" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Norway",
                Official = "Kingdom of Norway",
                Alternates = ["Norge", "Noreg", "Kongeriket Norge", "Kongeriket Noreg"],
                Native = new()
                {
                    ["nno"] = new() { Common = "Noreg", Official = "Kongeriket Noreg" },
                    ["nob"] = new() { Common = "Norge", Official = "Kongeriket Norge" },
                    ["smi"] = new() { Common = "Norgga", Official = "Norgga gonagasriika" },
                },
            },
            Codes = new() { Alpha2 = "NO", Alpha3 = "NOR", Ccn3 = "578", Cioc = "NOR" },
            Capitals = [new() { Name = "Oslo" }],
            Flag = new()
            {
                Emoji = "🇳🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/no.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/no.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 5610870,
            Languages = [new() { Iso6393 = "nno", Name = "Norwegian Nynorsk" }, new() { Iso6393 = "nob", Name = "Norwegian Bokmål" }, new() { Iso6393 = "smi", Name = "Sami" }],
            Currencies = [new() { Code = "NOK", Name = "Norwegian krone", Symbol = "kr" }],
            Borders = ["FIN", "SWE", "RUS"],
            Landlocked = false,
            Area = new() { Kilometers = 323802, Miles = 125020.6 },
            Coordinates = new() { Lat = 62, Lng = 10 },
            CallingCodes = ["47"],
            Tlds = [".no"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Norwegian", M = "Norwegian" },
                ["fra"] = new() { F = "Norvégienne", M = "Norvégien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Oman",
                Official = "Sultanate of Oman",
                Alternates = ["Salṭanat ʻUmān"],
                Native = new()
                {
                    ["ara"] = new() { Common = "عمان", Official = "سلطنة عمان" },
                },
            },
            Codes = new() { Alpha2 = "OM", Alpha3 = "OMN", Ccn3 = "512", Cioc = "OMA" },
            Capitals = [new() { Name = "Muscat" }],
            Flag = new()
            {
                Emoji = "🇴🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/om.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/om.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 5494691,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "OMR", Name = "Omani rial", Symbol = "ر.ع." }],
            Borders = ["SAU", "ARE", "YEM"],
            Landlocked = false,
            Area = new() { Kilometers = 309500, Miles = 119498.6 },
            Coordinates = new() { Lat = 21, Lng = 57 },
            CallingCodes = ["968"],
            Tlds = [".om"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Omani", M = "Omani" },
                ["fra"] = new() { F = "Omanaise", M = "Omanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Pakistan",
                Official = "Islamic Republic of Pakistan",
                Alternates = ["Pākistān", "Islāmī Jumhūriya'eh Pākistān"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Pakistan", Official = "Islamic Republic of Pakistan" },
                    ["urd"] = new() { Common = "پاكستان", Official = "اسلامی جمہوریۂ پاكستان" },
                },
            },
            Codes = new() { Alpha2 = "PK", Alpha3 = "PAK", Ccn3 = "586", Cioc = "PAK" },
            Capitals = [new() { Name = "Islamabad" }],
            Flag = new()
            {
                Emoji = "🇵🇰",
                UrlPng = "https://flags.restcountries.com/v5/w640/pk.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pk.svg",
            },
            Region = "Asia",
            Subregion = "Southern Asia",
            Population = 255219554,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "urd", Name = "Urdu" }],
            Currencies = [new() { Code = "PKR", Name = "Pakistani rupee", Symbol = "₨" }],
            Borders = ["AFG", "CHN", "IND", "IRN"],
            Landlocked = false,
            Area = new() { Kilometers = 881912, Miles = 340508 },
            Coordinates = new() { Lat = 30, Lng = 70 },
            CallingCodes = ["92"],
            Tlds = [".pk"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Pakistani", M = "Pakistani" },
                ["fra"] = new() { F = "Pakistanaise", M = "Pakistanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Palau",
                Official = "Republic of Palau",
                Alternates = ["Beluu er a Belau"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Palau", Official = "Republic of Palau" },
                    ["pau"] = new() { Common = "Belau", Official = "Beluu er a Belau" },
                },
            },
            Codes = new() { Alpha2 = "PW", Alpha3 = "PLW", Ccn3 = "585", Cioc = "PLW" },
            Capitals = [new() { Name = "Ngerulmud" }],
            Flag = new()
            {
                Emoji = "🇵🇼",
                UrlPng = "https://flags.restcountries.com/v5/w640/pw.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pw.svg",
            },
            Region = "Oceania",
            Subregion = "Micronesia",
            Population = 17663,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "pau", Name = "Palauan" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 459, Miles = 177.2 },
            Coordinates = new() { Lat = 7.5, Lng = 134.5 },
            CallingCodes = ["680"],
            Tlds = [".pw"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Palauan", M = "Palauan" },
                ["fra"] = new() { F = "Paluane", M = "Paluan" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Palestine",
                Official = "State of Palestine",
                Alternates = ["Palestine, State of", "Dawlat Filasṭin"],
                Native = new()
                {
                    ["ara"] = new() { Common = "فلسطين", Official = "دولة فلسطين" },
                },
            },
            Codes = new() { Alpha2 = "PS", Alpha3 = "PSE", Ccn3 = "275", Cioc = "PLE" },
            Capitals = [new() { Name = "Ramallah" }],
            Flag = new()
            {
                Emoji = "🇵🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/ps.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ps.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 5413596,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "EGP", Name = "Egyptian pound", Symbol = "E£" }, new() { Code = "ILS", Name = "Israeli new shekel", Symbol = "₪" }, new() { Code = "JOD", Name = "Jordanian dinar", Symbol = "JD" }],
            Borders = ["ISR", "EGY", "JOR"],
            Landlocked = false,
            Area = new() { Kilometers = 6220, Miles = 2401.6 },
            Coordinates = new() { Lat = 31.9, Lng = 35.2 },
            CallingCodes = ["970"],
            Tlds = [".ps", "فلسطين."],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Palestinian", M = "Palestinian" },
                ["fra"] = new() { F = "Palestinienne", M = "Palestinien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Panama",
                Official = "Republic of Panama",
                Alternates = ["República de Panamá"],
                Native = new()
                {
                    ["spa"] = new() { Common = "Panamá", Official = "República de Panamá" },
                },
            },
            Codes = new() { Alpha2 = "PA", Alpha3 = "PAN", Ccn3 = "591", Cioc = "PAN" },
            Capitals = [new() { Name = "Panama City" }],
            Flag = new()
            {
                Emoji = "🇵🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/pa.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pa.svg",
            },
            Region = "Americas",
            Subregion = "Central America",
            Population = 4571189,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "PAB", Name = "Panamanian balboa", Symbol = "B/." }, new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = ["COL", "CRI"],
            Landlocked = false,
            Area = new() { Kilometers = 75417, Miles = 29118.7 },
            Coordinates = new() { Lat = 9, Lng = -80 },
            CallingCodes = ["507"],
            Tlds = [".pa"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Panamanian", M = "Panamanian" },
                ["fra"] = new() { F = "Panaméenne", M = "Panaméen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Papua New Guinea",
                Official = "Independent State of Papua New Guinea",
                Alternates = ["Independen Stet bilong Papua Niugini"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Papua New Guinea", Official = "Independent State of Papua New Guinea" },
                    ["hmo"] = new() { Common = "Papua Niu Gini", Official = "Independen Stet bilong Papua Niugini" },
                    ["tpi"] = new() { Common = "Papua Niugini", Official = "Independen Stet bilong Papua Niugini" },
                },
            },
            Codes = new() { Alpha2 = "PG", Alpha3 = "PNG", Ccn3 = "598", Cioc = "PNG" },
            Capitals = [new() { Name = "Port Moresby" }],
            Flag = new()
            {
                Emoji = "🇵🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/pg.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pg.svg",
            },
            Region = "Oceania",
            Subregion = "Melanesia",
            Population = 10762817,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "hmo", Name = "Hiri Motu" }, new() { Iso6393 = "tpi", Name = "Tok Pisin" }],
            Currencies = [new() { Code = "PGK", Name = "Papua New Guinean kina", Symbol = "K" }],
            Borders = ["IDN"],
            Landlocked = false,
            Area = new() { Kilometers = 462840, Miles = 178703.4 },
            Coordinates = new() { Lat = -6, Lng = 147 },
            CallingCodes = ["675"],
            Tlds = [".pg"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Papua New Guinean", M = "Papua New Guinean" },
                ["fra"] = new() { F = "Papouasienne", M = "Papouasien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Paraguay",
                Official = "Republic of Paraguay",
                Alternates = ["República del Paraguay", "Tetã Paraguái"],
                Native = new()
                {
                    ["grn"] = new() { Common = "Paraguái", Official = "Tetã Paraguái" },
                    ["spa"] = new() { Common = "Paraguay", Official = "República de Paraguay" },
                },
            },
            Codes = new() { Alpha2 = "PY", Alpha3 = "PRY", Ccn3 = "600", Cioc = "PAR" },
            Capitals = [new() { Name = "Asunción" }],
            Flag = new()
            {
                Emoji = "🇵🇾",
                UrlPng = "https://flags.restcountries.com/v5/w640/py.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/py.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 7013078,
            Languages = [new() { Iso6393 = "grn", Name = "Guaraní" }, new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "PYG", Name = "Paraguayan guaraní", Symbol = "₲" }],
            Borders = ["ARG", "BOL", "BRA"],
            Landlocked = true,
            Area = new() { Kilometers = 406752, Miles = 157047.8 },
            Coordinates = new() { Lat = -23, Lng = -58 },
            CallingCodes = ["595"],
            Tlds = [".py"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Paraguayan", M = "Paraguayan" },
                ["fra"] = new() { F = "Paraguayenne", M = "Paraguayen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Peru",
                Official = "Republic of Peru",
                Alternates = ["República del Perú"],
                Native = new()
                {
                    ["aym"] = new() { Common = "Piruw", Official = "Piruw Suyu" },
                    ["que"] = new() { Common = "Piruw", Official = "Piruw Ripuwlika" },
                    ["spa"] = new() { Common = "Perú", Official = "República del Perú" },
                },
            },
            Codes = new() { Alpha2 = "PE", Alpha3 = "PER", Ccn3 = "604", Cioc = "PER" },
            Capitals = [new() { Name = "Lima" }],
            Flag = new()
            {
                Emoji = "🇵🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/pe.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pe.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 34576665,
            Languages = [new() { Iso6393 = "aym", Name = "Aymara" }, new() { Iso6393 = "que", Name = "Quechua" }, new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "PEN", Name = "Peruvian sol", Symbol = "S/." }],
            Borders = ["BOL", "BRA", "CHL", "COL", "ECU"],
            Landlocked = false,
            Area = new() { Kilometers = 1285216, Miles = 496224.5 },
            Coordinates = new() { Lat = -10, Lng = -76 },
            CallingCodes = ["51"],
            Tlds = [".pe"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Peruvian", M = "Peruvian" },
                ["fra"] = new() { F = "Péruvienne", M = "Péruvien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Philippines",
                Official = "Republic of the Philippines",
                Alternates = ["Repúblika ng Pilipinas"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Philippines", Official = "Republic of the Philippines" },
                    ["fil"] = new() { Common = "Pilipinas", Official = "Republika ng Pilipinas" },
                },
            },
            Codes = new() { Alpha2 = "PH", Alpha3 = "PHL", Ccn3 = "608", Cioc = "PHI" },
            Capitals = [new() { Name = "Manila" }],
            Flag = new()
            {
                Emoji = "🇵🇭",
                UrlPng = "https://flags.restcountries.com/v5/w640/ph.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ph.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 116786962,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fil", Name = "Filipino" }],
            Currencies = [new() { Code = "PHP", Name = "Philippine peso", Symbol = "₱" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 342353, Miles = 132183.2 },
            Coordinates = new() { Lat = 13, Lng = 122 },
            CallingCodes = ["63"],
            Tlds = [".ph"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Filipino", M = "Filipino" },
                ["fra"] = new() { F = "Philippine", M = "Philippin" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Pitcairn Islands",
                Official = "Pitcairn Group of Islands",
                Alternates = ["Pitcairn", "Pitcairn Henderson Ducie and Oeno Islands"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Pitcairn Islands", Official = "Pitcairn Group of Islands" },
                },
            },
            Codes = new() { Alpha2 = "PN", Alpha3 = "PCN", Ccn3 = "612", Cioc = "" },
            Capitals = [new() { Name = "Adamstown" }],
            Flag = new()
            {
                Emoji = "🇵🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/pn.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pn.svg",
            },
            Region = "Oceania",
            Subregion = "Polynesia",
            Population = 50,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "NZD", Name = "New Zealand dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 47, Miles = 18.1 },
            Coordinates = new() { Lat = -25.06666666, Lng = -130.1 },
            CallingCodes = ["64"],
            Tlds = [".pn"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Pitcairn Islander", M = "Pitcairn Islander" },
                ["fra"] = new() { F = "Pitcairnaise", M = "Pitcairnais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Poland",
                Official = "Republic of Poland",
                Alternates = ["Rzeczpospolita Polska"],
                Native = new()
                {
                    ["pol"] = new() { Common = "Polska", Official = "Rzeczpospolita Polska" },
                },
            },
            Codes = new() { Alpha2 = "PL", Alpha3 = "POL", Ccn3 = "616", Cioc = "POL" },
            Capitals = [new() { Name = "Warsaw" }],
            Flag = new()
            {
                Emoji = "🇵🇱",
                UrlPng = "https://flags.restcountries.com/v5/w640/pl.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pl.svg",
            },
            Region = "Europe",
            Subregion = "Central Europe",
            Population = 36435861,
            Languages = [new() { Iso6393 = "pol", Name = "Polish" }],
            Currencies = [new() { Code = "PLN", Name = "Polish złoty", Symbol = "zł" }],
            Borders = ["BLR", "CZE", "DEU", "LTU", "RUS", "SVK", "UKR"],
            Landlocked = false,
            Area = new() { Kilometers = 312679, Miles = 120726 },
            Coordinates = new() { Lat = 52, Lng = 20 },
            CallingCodes = ["48"],
            Tlds = [".pl"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Polish", M = "Polish" },
                ["fra"] = new() { F = "Polonaise", M = "Polonais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Portugal",
                Official = "Portuguese Republic",
                Alternates = ["Portuguesa", "República Portuguesa"],
                Native = new()
                {
                    ["por"] = new() { Common = "Portugal", Official = "República português" },
                },
            },
            Codes = new() { Alpha2 = "PT", Alpha3 = "PRT", Ccn3 = "620", Cioc = "POR" },
            Capitals = [new() { Name = "Lisbon" }],
            Flag = new()
            {
                Emoji = "🇵🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/pt.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pt.svg",
            },
            Region = "Europe",
            Subregion = "Southern Europe",
            Population = 10804871,
            Languages = [new() { Iso6393 = "por", Name = "Portuguese" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["ESP"],
            Landlocked = false,
            Area = new() { Kilometers = 92090, Miles = 35556.1 },
            Coordinates = new() { Lat = 39.5, Lng = -8 },
            CallingCodes = ["351"],
            Tlds = [".pt"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Portuguese", M = "Portuguese" },
                ["fra"] = new() { F = "Portugaise", M = "Portugais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Puerto Rico",
                Official = "Commonwealth of Puerto Rico",
                Alternates = ["Estado Libre Asociado de Puerto Rico"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Puerto Rico", Official = "Commonwealth of Puerto Rico" },
                    ["spa"] = new() { Common = "Puerto Rico", Official = "Estado Libre Asociado de Puerto Rico" },
                },
            },
            Codes = new() { Alpha2 = "PR", Alpha3 = "PRI", Ccn3 = "630", Cioc = "PUR" },
            Capitals = [new() { Name = "San Juan" }],
            Flag = new()
            {
                Emoji = "🇵🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/pr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pr.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 3184835,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 8870, Miles = 3424.7 },
            Coordinates = new() { Lat = 18.25, Lng = -66.5 },
            CallingCodes = ["1787", "1939"],
            Tlds = [".pr"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Puerto Rican", M = "Puerto Rican" },
                ["fra"] = new() { F = "Portoricaine", M = "Portoricain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Qatar",
                Official = "State of Qatar",
                Alternates = ["Dawlat Qaṭar"],
                Native = new()
                {
                    ["ara"] = new() { Common = "قطر", Official = "دولة قطر" },
                },
            },
            Codes = new() { Alpha2 = "QA", Alpha3 = "QAT", Ccn3 = "634", Cioc = "QAT" },
            Capitals = [new() { Name = "Doha" }],
            Flag = new()
            {
                Emoji = "🇶🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/qa.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/qa.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 2972215,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "QAR", Name = "Qatari riyal", Symbol = "ر.ق" }],
            Borders = ["SAU"],
            Landlocked = false,
            Area = new() { Kilometers = 11586, Miles = 4473.4 },
            Coordinates = new() { Lat = 25.5, Lng = 51.25 },
            CallingCodes = ["974"],
            Tlds = [".qa", "قطر."],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Qatari", M = "Qatari" },
                ["fra"] = new() { F = "Qatarienne", M = "Qatarien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Romania",
                Official = "Romania",
                Alternates = ["Rumania", "Roumania", "România"],
                Native = new()
                {
                    ["ron"] = new() { Common = "România", Official = "România" },
                },
            },
            Codes = new() { Alpha2 = "RO", Alpha3 = "ROU", Ccn3 = "642", Cioc = "ROU" },
            Capitals = [new() { Name = "Bucharest" }],
            Flag = new()
            {
                Emoji = "🇷🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/ro.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ro.svg",
            },
            Region = "Europe",
            Subregion = "Southeast Europe",
            Population = 19020271,
            Languages = [new() { Iso6393 = "ron", Name = "Romanian" }],
            Currencies = [new() { Code = "RON", Name = "Romanian leu", Symbol = "lei" }],
            Borders = ["BGR", "HUN", "MDA", "SRB", "UKR"],
            Landlocked = false,
            Area = new() { Kilometers = 238391, Miles = 92043.2 },
            Coordinates = new() { Lat = 46, Lng = 25 },
            CallingCodes = ["40"],
            Tlds = [".ro"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Romanian", M = "Romanian" },
                ["fra"] = new() { F = "Roumaine", M = "Roumain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Russia",
                Official = "Russian Federation",
                Alternates = ["Российская Федерация"],
                Native = new()
                {
                    ["rus"] = new() { Common = "Россия", Official = "Российская Федерация" },
                },
            },
            Codes = new() { Alpha2 = "RU", Alpha3 = "RUS", Ccn3 = "643", Cioc = "RUS" },
            Capitals = [new() { Name = "Moscow" }],
            Flag = new()
            {
                Emoji = "🇷🇺",
                UrlPng = "https://flags.restcountries.com/v5/w640/ru.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ru.svg",
            },
            Region = "Europe",
            Subregion = "Eastern Europe",
            Population = 143513328,
            Languages = [new() { Iso6393 = "rus", Name = "Russian" }],
            Currencies = [new() { Code = "RUB", Name = "Russian ruble", Symbol = "₽" }],
            Borders = ["AZE", "BLR", "CHN", "EST", "FIN", "GEO", "KAZ", "PRK", "LVA", "LTU", "MNG", "NOR", "POL", "UKR"],
            Landlocked = false,
            Area = new() { Kilometers = 17098242, Miles = 6601665.4 },
            Coordinates = new() { Lat = 60, Lng = 100 },
            CallingCodes = ["73", "74", "75", "78", "79"],
            Tlds = [".ru", ".su", ".рф"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Russian", M = "Russian" },
                ["fra"] = new() { F = "Russe", M = "Russe" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Rwanda",
                Official = "Republic of Rwanda",
                Alternates = ["Repubulika y'u Rwanda", "République du Rwanda"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Rwanda", Official = "Republic of Rwanda" },
                    ["fra"] = new() { Common = "Rwanda", Official = "République rwandaise" },
                    ["kin"] = new() { Common = "Rwanda", Official = "Repubulika y'u Rwanda" },
                },
            },
            Codes = new() { Alpha2 = "RW", Alpha3 = "RWA", Ccn3 = "646", Cioc = "RWA" },
            Capitals = [new() { Name = "Kigali" }],
            Flag = new()
            {
                Emoji = "🇷🇼",
                UrlPng = "https://flags.restcountries.com/v5/w640/rw.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/rw.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 14569341,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "kin", Name = "Kinyarwanda" }],
            Currencies = [new() { Code = "RWF", Name = "Rwandan franc", Symbol = "Fr" }],
            Borders = ["BDI", "COD", "TZA", "UGA"],
            Landlocked = true,
            Area = new() { Kilometers = 26338, Miles = 10169.2 },
            Coordinates = new() { Lat = -2, Lng = 30 },
            CallingCodes = ["250"],
            Tlds = [".rw"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Rwandan", M = "Rwandan" },
                ["fra"] = new() { F = "Rwandaise", M = "Rwandais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Réunion",
                Official = "Réunion Island",
                Alternates = ["Reunion"],
                Native = new()
                {
                    ["fra"] = new() { Common = "La Réunion", Official = "Ile de la Réunion" },
                },
            },
            Codes = new() { Alpha2 = "RE", Alpha3 = "REU", Ccn3 = "638", Cioc = "" },
            Capitals = [new() { Name = "Saint-Denis" }],
            Flag = new()
            {
                Emoji = "🇷🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/re.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/re.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 896000,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 2511, Miles = 969.5 },
            Coordinates = new() { Lat = -21.15, Lng = 55.5 },
            CallingCodes = ["262"],
            Tlds = [".re"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Réunionese", M = "Réunionese" },
                ["fra"] = new() { F = "Réunionnaise", M = "Réunionnais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Saint Barthélemy",
                Official = "Collectivity of Saint Barthélemy",
                Alternates = ["St. Barthelemy", "Collectivité de Saint-Barthélemy"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Saint-Barthélemy", Official = "Collectivité de Saint-Barthélemy" },
                },
            },
            Codes = new() { Alpha2 = "BL", Alpha3 = "BLM", Ccn3 = "652", Cioc = "" },
            Capitals = [new() { Name = "Gustavia" }],
            Flag = new()
            {
                Emoji = "🇧🇱",
                UrlPng = "https://flags.restcountries.com/v5/w640/bl.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/bl.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 10562,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 21, Miles = 8.1 },
            Coordinates = new() { Lat = 18.5, Lng = -63.41666666 },
            CallingCodes = ["590"],
            Tlds = [".bl"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Saint Barthélemy Islander", M = "Saint Barthélemy Islander" },
                ["fra"] = new() { F = "Barthéloméenne", M = "Barthéloméen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Saint Helena, Ascension and Tristan da Cunha",
                Official = "Saint Helena, Ascension and Tristan da Cunha",
                Alternates = ["Saint Helena", "St. Helena, Ascension and Tristan da Cunha"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Saint Helena, Ascension and Tristan da Cunha", Official = "Saint Helena, Ascension and Tristan da Cunha" },
                },
            },
            Codes = new() { Alpha2 = "SH", Alpha3 = "SHN", Ccn3 = "654", Cioc = "" },
            Capitals = [new() { Name = "Jamestown" }],
            Flag = new()
            {
                Emoji = "🇸🇭",
                UrlPng = "https://flags.restcountries.com/v5/w640/sh.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sh.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 5500,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "GBP", Name = "Pound sterling", Symbol = "£" }, new() { Code = "SHP", Name = "Saint Helena pound", Symbol = "£" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 394, Miles = 152.1 },
            Coordinates = new() { Lat = -15.95, Lng = -5.72 },
            CallingCodes = ["290", "247"],
            Tlds = [".sh", ".ac"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Saint Helenian", M = "Saint Helenian" },
                ["fra"] = new() { F = "Sainte-Hélénoise", M = "Sainte-Hélènois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Saint Kitts and Nevis",
                Official = "Federation of Saint Christopher and Nevis",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Saint Kitts and Nevis", Official = "Federation of Saint Christopher and Nevis" },
                },
            },
            Codes = new() { Alpha2 = "KN", Alpha3 = "KNA", Ccn3 = "659", Cioc = "SKN" },
            Capitals = [new() { Name = "Basseterre" }],
            Flag = new()
            {
                Emoji = "🇰🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/kn.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/kn.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 46922,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "XCD", Name = "Eastern Caribbean dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 261, Miles = 100.8 },
            Coordinates = new() { Lat = 17.33333333, Lng = -62.75 },
            CallingCodes = ["1869"],
            Tlds = [".kn"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Kittitian or Nevisian", M = "Kittitian or Nevisian" },
                ["fra"] = new() { F = "Kittitienne-et-nevicienne", M = "Kittitien-et-nevicien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Saint Lucia",
                Official = "Saint Lucia",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Saint Lucia", Official = "Saint Lucia" },
                },
            },
            Codes = new() { Alpha2 = "LC", Alpha3 = "LCA", Ccn3 = "662", Cioc = "LCA" },
            Capitals = [new() { Name = "Castries" }],
            Flag = new()
            {
                Emoji = "🇱🇨",
                UrlPng = "https://flags.restcountries.com/v5/w640/lc.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/lc.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 180149,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "XCD", Name = "Eastern Caribbean dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 616, Miles = 237.8 },
            Coordinates = new() { Lat = 13.88333333, Lng = -60.96666666 },
            CallingCodes = ["1758"],
            Tlds = [".lc"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Saint Lucian", M = "Saint Lucian" },
                ["fra"] = new() { F = "Saint-Lucienne", M = "Saint-Lucien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Saint Martin",
                Official = "Saint Martin",
                Alternates = ["Collectivity of Saint Martin", "Collectivité de Saint-Martin", "Saint Martin (French part)"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Saint-Martin", Official = "Saint-Martin" },
                },
            },
            Codes = new() { Alpha2 = "MF", Alpha3 = "MAF", Ccn3 = "663", Cioc = "" },
            Capitals = [new() { Name = "Marigot" }],
            Flag = new()
            {
                Emoji = "🇲🇫",
                UrlPng = "https://flags.restcountries.com/v5/w640/mf.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/mf.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 24941,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["SXM"],
            Landlocked = false,
            Area = new() { Kilometers = 53, Miles = 20.5 },
            Coordinates = new() { Lat = 18.08333333, Lng = -63.95 },
            CallingCodes = ["590"],
            Tlds = [".fr", ".gp"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Saint Martin Islander", M = "Saint Martin Islander" },
                ["fra"] = new() { F = "Saint-Martinoise", M = "Saint-Martinois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Saint Pierre and Miquelon",
                Official = "Saint Pierre and Miquelon",
                Alternates = ["Collectivité territoriale de Saint-Pierre-et-Miquelon"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Saint-Pierre-et-Miquelon", Official = "Collectivité territoriale de Saint-Pierre-et-Miquelon" },
                },
            },
            Codes = new() { Alpha2 = "PM", Alpha3 = "SPM", Ccn3 = "666", Cioc = "" },
            Capitals = [new() { Name = "Saint-Pierre" }],
            Flag = new()
            {
                Emoji = "🇵🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/pm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/pm.svg",
            },
            Region = "Americas",
            Subregion = "North America",
            Population = 5800,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 242, Miles = 93.4 },
            Coordinates = new() { Lat = 46.83333333, Lng = -56.33333333 },
            CallingCodes = ["508"],
            Tlds = [".pm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Saint-Pierrais, Miquelonnais", M = "Saint-Pierrais, Miquelonnais" },
                ["fra"] = new() { F = "Saint-Pierraise, Miquelonaise", M = "Saint-Pierrais, Miquelonais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Saint Vincent and the Grenadines",
                Official = "Saint Vincent and the Grenadines",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Saint Vincent and the Grenadines", Official = "Saint Vincent and the Grenadines" },
                },
            },
            Codes = new() { Alpha2 = "VC", Alpha3 = "VCT", Ccn3 = "670", Cioc = "VIN" },
            Capitals = [new() { Name = "Kingstown" }],
            Flag = new()
            {
                Emoji = "🇻🇨",
                UrlPng = "https://flags.restcountries.com/v5/w640/vc.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/vc.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 99924,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "XCD", Name = "Eastern Caribbean dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 389, Miles = 150.2 },
            Coordinates = new() { Lat = 13.25, Lng = -61.2 },
            CallingCodes = ["1784"],
            Tlds = [".vc"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Saint Vincentian", M = "Saint Vincentian" },
                ["fra"] = new() { F = "Vincentaise", M = "Vincentais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Samoa",
                Official = "Independent State of Samoa",
                Alternates = ["Malo Saʻoloto Tutoʻatasi o Sāmoa"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Samoa", Official = "Independent State of Samoa" },
                    ["smo"] = new() { Common = "Sāmoa", Official = "Malo Saʻoloto Tutoʻatasi o Sāmoa" },
                },
            },
            Codes = new() { Alpha2 = "WS", Alpha3 = "WSM", Ccn3 = "882", Cioc = "SAM" },
            Capitals = [new() { Name = "Apia" }],
            Flag = new()
            {
                Emoji = "🇼🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/ws.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ws.svg",
            },
            Region = "Oceania",
            Subregion = "Polynesia",
            Population = 219306,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "smo", Name = "Samoan" }],
            Currencies = [new() { Code = "WST", Name = "Samoan tālā", Symbol = "T" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 2842, Miles = 1097.3 },
            Coordinates = new() { Lat = -13.58333333, Lng = -172.33333333 },
            CallingCodes = ["685"],
            Tlds = [".ws"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Samoan", M = "Samoan" },
                ["fra"] = new() { F = "Samoane", M = "Samoan" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "San Marino",
                Official = "Most Serene Republic of San Marino",
                Alternates = ["Republic of San Marino", "Repubblica di San Marino"],
                Native = new()
                {
                    ["ita"] = new() { Common = "San Marino", Official = "Serenissima Repubblica di San Marino" },
                },
            },
            Codes = new() { Alpha2 = "SM", Alpha3 = "SMR", Ccn3 = "674", Cioc = "SMR" },
            Capitals = [new() { Name = "City of San Marino" }],
            Flag = new()
            {
                Emoji = "🇸🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/sm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sm.svg",
            },
            Region = "Europe",
            Subregion = "Southern Europe",
            Population = 34109,
            Languages = [new() { Iso6393 = "ita", Name = "Italian" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["ITA"],
            Landlocked = true,
            Area = new() { Kilometers = 61, Miles = 23.6 },
            Coordinates = new() { Lat = 43.76666666, Lng = 12.41666666 },
            CallingCodes = ["378"],
            Tlds = [".sm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Sammarinese", M = "Sammarinese" },
                ["fra"] = new() { F = "Saint-Marinaise", M = "Saint-Marinais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Saudi Arabia",
                Official = "Kingdom of Saudi Arabia",
                Alternates = ["Saudi", "Al-Mamlakah al-‘Arabiyyah as-Su‘ūdiyyah"],
                Native = new()
                {
                    ["ara"] = new() { Common = "السعودية", Official = "المملكة العربية السعودية" },
                },
            },
            Codes = new() { Alpha2 = "SA", Alpha3 = "SAU", Ccn3 = "682", Cioc = "KSA" },
            Capitals = [new() { Name = "Riyadh" }],
            Flag = new()
            {
                Emoji = "🇸🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/sa.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sa.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 36973555,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "SAR", Name = "Saudi riyal", Symbol = "ر.س" }],
            Borders = ["IRQ", "JOR", "KWT", "OMN", "QAT", "ARE", "YEM"],
            Landlocked = false,
            Area = new() { Kilometers = 2149690, Miles = 829999.6 },
            Coordinates = new() { Lat = 25, Lng = 45 },
            CallingCodes = ["966"],
            Tlds = [".sa", ".السعودية"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Saudi Arabian", M = "Saudi Arabian" },
                ["fra"] = new() { F = "Saoudienne", M = "Saoudien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Senegal",
                Official = "Republic of Senegal",
                Alternates = ["République du Sénégal"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Sénégal", Official = "République du Sénégal" },
                },
            },
            Codes = new() { Alpha2 = "SN", Alpha3 = "SEN", Ccn3 = "686", Cioc = "SEN" },
            Capitals = [new() { Name = "Dakar" }],
            Flag = new()
            {
                Emoji = "🇸🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/sn.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sn.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 18931966,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XOF", Name = "West African CFA franc", Symbol = "Fr" }],
            Borders = ["GMB", "GIN", "GNB", "MLI", "MRT"],
            Landlocked = false,
            Area = new() { Kilometers = 196722, Miles = 75954.8 },
            Coordinates = new() { Lat = 14, Lng = -14 },
            CallingCodes = ["221"],
            Tlds = [".sn"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Senegalese", M = "Senegalese" },
                ["fra"] = new() { F = "Sénégalaise", M = "Sénégalais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Serbia",
                Official = "Republic of Serbia",
                Alternates = ["Srbija", "Republika Srbija", "Србија", "Република Србија"],
                Native = new()
                {
                    ["srp"] = new() { Common = "Србија", Official = "Република Србија" },
                },
            },
            Codes = new() { Alpha2 = "RS", Alpha3 = "SRB", Ccn3 = "688", Cioc = "SRB" },
            Capitals = [new() { Name = "Belgrade" }],
            Flag = new()
            {
                Emoji = "🇷🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/rs.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/rs.svg",
            },
            Region = "Europe",
            Subregion = "Southeast Europe",
            Population = 6549143,
            Languages = [new() { Iso6393 = "srp", Name = "Serbian" }],
            Currencies = [new() { Code = "RSD", Name = "Serbian dinar", Symbol = "дин." }],
            Borders = ["BIH", "BGR", "HRV", "HUN", "UNK", "MKD", "MNE", "ROU"],
            Landlocked = true,
            Area = new() { Kilometers = 88361, Miles = 34116.4 },
            Coordinates = new() { Lat = 44, Lng = 21 },
            CallingCodes = ["381"],
            Tlds = [".rs", ".срб"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Serbian", M = "Serbian" },
                ["fra"] = new() { F = "Serbe", M = "Serbe" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Seychelles",
                Official = "Republic of Seychelles",
                Alternates = ["Repiblik Sesel", "République des Seychelles"],
                Native = new()
                {
                    ["crs"] = new() { Common = "Sesel", Official = "Repiblik Sesel" },
                    ["eng"] = new() { Common = "Seychelles", Official = "Republic of Seychelles" },
                    ["fra"] = new() { Common = "Seychelles", Official = "République des Seychelles" },
                },
            },
            Codes = new() { Alpha2 = "SC", Alpha3 = "SYC", Ccn3 = "690", Cioc = "SEY" },
            Capitals = [new() { Name = "Victoria" }],
            Flag = new()
            {
                Emoji = "🇸🇨",
                UrlPng = "https://flags.restcountries.com/v5/w640/sc.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sc.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 122730,
            Languages = [new() { Iso6393 = "crs", Name = "Seychellois Creole" }, new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "SCR", Name = "Seychellois rupee", Symbol = "₨" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 452, Miles = 174.5 },
            Coordinates = new() { Lat = -4.58333333, Lng = 55.66666666 },
            CallingCodes = ["248"],
            Tlds = [".sc"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Seychellois", M = "Seychellois" },
                ["fra"] = new() { F = "Seychelloise", M = "Seychellois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Sierra Leone",
                Official = "Republic of Sierra Leone",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Sierra Leone", Official = "Republic of Sierra Leone" },
                },
            },
            Codes = new() { Alpha2 = "SL", Alpha3 = "SLE", Ccn3 = "694", Cioc = "SLE" },
            Capitals = [new() { Name = "Freetown" }],
            Flag = new()
            {
                Emoji = "🇸🇱",
                UrlPng = "https://flags.restcountries.com/v5/w640/sl.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sl.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 8819794,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "SLE", Name = "Sierra Leonean leone", Symbol = "Le" }],
            Borders = ["GIN", "LBR"],
            Landlocked = false,
            Area = new() { Kilometers = 71740, Miles = 27699 },
            Coordinates = new() { Lat = 8.5, Lng = -11.5 },
            CallingCodes = ["232"],
            Tlds = [".sl"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Sierra Leonean", M = "Sierra Leonean" },
                ["fra"] = new() { F = "Sierra-leonaise", M = "Sierra-leonais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Singapore",
                Official = "Republic of Singapore",
                Alternates = ["Singapura", "Republik Singapura", "新加坡共和国"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Singapore", Official = "Republic of Singapore" },
                    ["msa"] = new() { Common = "Singapura", Official = "Republik Singapura" },
                    ["tam"] = new() { Common = "சிங்கப்பூர்", Official = "சிங்கப்பூர் குடியரசு" },
                    ["zho"] = new() { Common = "新加坡", Official = "新加坡共和国" },
                },
            },
            Codes = new() { Alpha2 = "SG", Alpha3 = "SGP", Ccn3 = "702", Cioc = "SGP" },
            Capitals = [new() { Name = "Singapore" }],
            Flag = new()
            {
                Emoji = "🇸🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/sg.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sg.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 6111175,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "msa", Name = "Malay" }, new() { Iso6393 = "tam", Name = "Tamil" }, new() { Iso6393 = "zho", Name = "Chinese" }],
            Currencies = [new() { Code = "SGD", Name = "Singapore dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 710, Miles = 274.1 },
            Coordinates = new() { Lat = 1.36666666, Lng = 103.8 },
            CallingCodes = ["65"],
            Tlds = [".sg", ".新加坡", ".சிங்கப்பூர்"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Singaporean", M = "Singaporean" },
                ["fra"] = new() { F = "Singapourienne", M = "Singapourien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Sint Maarten",
                Official = "Sint Maarten",
                Alternates = ["Sint Maarten (Dutch part)"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Sint Maarten", Official = "Sint Maarten" },
                    ["fra"] = new() { Common = "Saint-Martin", Official = "Saint-Martin" },
                    ["nld"] = new() { Common = "Sint Maarten", Official = "Sint Maarten" },
                },
            },
            Codes = new() { Alpha2 = "SX", Alpha3 = "SXM", Ccn3 = "534", Cioc = "" },
            Capitals = [new() { Name = "Philipsburg" }],
            Flag = new()
            {
                Emoji = "🇸🇽",
                UrlPng = "https://flags.restcountries.com/v5/w640/sx.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sx.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 43923,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "nld", Name = "Dutch" }],
            Currencies = [new() { Code = "ANG", Name = "Netherlands Antillean guilder", Symbol = "ƒ" }],
            Borders = ["MAF"],
            Landlocked = false,
            Area = new() { Kilometers = 34, Miles = 13.1 },
            Coordinates = new() { Lat = 18.033333, Lng = -63.05 },
            CallingCodes = ["1721"],
            Tlds = [".sx"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "St. Maartener", M = "St. Maartener" },
                ["fra"] = new() { F = "Saint-Martinoise", M = "Saint-Martinois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Slovakia",
                Official = "Slovak Republic",
                Alternates = ["Slovenská republika"],
                Native = new()
                {
                    ["slk"] = new() { Common = "Slovensko", Official = "Slovenská republika" },
                },
            },
            Codes = new() { Alpha2 = "SK", Alpha3 = "SVK", Ccn3 = "703", Cioc = "SVK" },
            Capitals = [new() { Name = "Bratislava" }],
            Flag = new()
            {
                Emoji = "🇸🇰",
                UrlPng = "https://flags.restcountries.com/v5/w640/sk.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sk.svg",
            },
            Region = "Europe",
            Subregion = "Central Europe",
            Population = 5413813,
            Languages = [new() { Iso6393 = "slk", Name = "Slovak" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["AUT", "CZE", "HUN", "POL", "UKR"],
            Landlocked = true,
            Area = new() { Kilometers = 49037, Miles = 18933.3 },
            Coordinates = new() { Lat = 48.66666666, Lng = 19.5 },
            CallingCodes = ["421"],
            Tlds = [".sk"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Slovak", M = "Slovak" },
                ["fra"] = new() { F = "Slovaque", M = "Slovaque" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Slovenia",
                Official = "Republic of Slovenia",
                Alternates = ["Republika Slovenija"],
                Native = new()
                {
                    ["slv"] = new() { Common = "Slovenija", Official = "Republika Slovenija" },
                },
            },
            Codes = new() { Alpha2 = "SI", Alpha3 = "SVN", Ccn3 = "705", Cioc = "SLO" },
            Capitals = [new() { Name = "Ljubljana" }],
            Flag = new()
            {
                Emoji = "🇸🇮",
                UrlPng = "https://flags.restcountries.com/v5/w640/si.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/si.svg",
            },
            Region = "Europe",
            Subregion = "Central Europe",
            Population = 2130986,
            Languages = [new() { Iso6393 = "slv", Name = "Slovene" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["AUT", "HRV", "ITA", "HUN"],
            Landlocked = false,
            Area = new() { Kilometers = 20273, Miles = 7827.4 },
            Coordinates = new() { Lat = 46.11666666, Lng = 14.81666666 },
            CallingCodes = ["386"],
            Tlds = [".si"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Slovene", M = "Slovene" },
                ["fra"] = new() { F = "Slovène", M = "Slovène" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Solomon Islands",
                Official = "Solomon Islands",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Solomon Islands", Official = "Solomon Islands" },
                },
            },
            Codes = new() { Alpha2 = "SB", Alpha3 = "SLB", Ccn3 = "090", Cioc = "SOL" },
            Capitals = [new() { Name = "Honiara" }],
            Flag = new()
            {
                Emoji = "🇸🇧",
                UrlPng = "https://flags.restcountries.com/v5/w640/sb.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sb.svg",
            },
            Region = "Oceania",
            Subregion = "Melanesia",
            Population = 838645,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "SBD", Name = "Solomon Islands dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 28896, Miles = 11156.8 },
            Coordinates = new() { Lat = -8, Lng = 159 },
            CallingCodes = ["677"],
            Tlds = [".sb"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Solomon Islander", M = "Solomon Islander" },
                ["fra"] = new() { F = "Salomonienne", M = "Salomonien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Somalia",
                Official = "Federal Republic of Somalia",
                Alternates = ["aṣ-Ṣūmāl", "Jamhuuriyadda Federaalka Soomaaliya", "Jumhūriyyat aṣ-Ṣūmāl al-Fiderāliyya"],
                Native = new()
                {
                    ["ara"] = new() { Common = "الصومال", Official = "جمهورية الصومال الفيدرالية" },
                    ["som"] = new() { Common = "Soomaaliya", Official = "Jamhuuriyadda Federaalka Soomaaliya" },
                },
            },
            Codes = new() { Alpha2 = "SO", Alpha3 = "SOM", Ccn3 = "706", Cioc = "SOM" },
            Capitals = [new() { Name = "Mogadishu" }],
            Flag = new()
            {
                Emoji = "🇸🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/so.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/so.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 19654739,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }, new() { Iso6393 = "som", Name = "Somali" }],
            Currencies = [new() { Code = "SOS", Name = "Somali shilling", Symbol = "Sh" }],
            Borders = ["DJI", "ETH", "KEN"],
            Landlocked = false,
            Area = new() { Kilometers = 637657, Miles = 246200.6 },
            Coordinates = new() { Lat = 10, Lng = 49 },
            CallingCodes = ["252"],
            Tlds = [".so"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Somali", M = "Somali" },
                ["fra"] = new() { F = "Somalienne", M = "Somalien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "South Africa",
                Official = "Republic of South Africa",
                Alternates = ["RSA", "Suid-Afrika"],
                Native = new()
                {
                    ["afr"] = new() { Common = "South Africa", Official = "Republiek van Suid-Afrika" },
                    ["eng"] = new() { Common = "South Africa", Official = "Republic of South Africa" },
                    ["nbl"] = new() { Common = "Sewula Afrika", Official = "IRiphabliki yeSewula Afrika" },
                    ["nso"] = new() { Common = "Afrika-Borwa", Official = "Rephaboliki ya Afrika-Borwa " },
                    ["sot"] = new() { Common = "Afrika Borwa", Official = "Rephaboliki ya Afrika Borwa" },
                    ["ssw"] = new() { Common = "Ningizimu Afrika", Official = "IRiphabhulikhi yeNingizimu Afrika" },
                    ["tsn"] = new() { Common = "Aforika Borwa", Official = "Rephaboliki ya Aforika Borwa" },
                    ["tso"] = new() { Common = "Afrika Dzonga", Official = "Riphabliki ra Afrika Dzonga" },
                    ["ven"] = new() { Common = "Afurika Tshipembe", Official = "Riphabuḽiki ya Afurika Tshipembe" },
                    ["xho"] = new() { Common = "Mzantsi Afrika", Official = "IRiphabliki yaseMzantsi Afrika" },
                    ["zul"] = new() { Common = "Ningizimu Afrika", Official = "IRiphabliki yaseNingizimu Afrika" },
                },
            },
            Codes = new() { Alpha2 = "ZA", Alpha3 = "ZAF", Ccn3 = "710", Cioc = "RSA" },
            Capitals = [new() { Name = "Pretoria" }, new() { Name = "Bloemfontein" }, new() { Name = "Cape Town" }],
            Flag = new()
            {
                Emoji = "🇿🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/za.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/za.svg",
            },
            Region = "Africa",
            Subregion = "Southern Africa",
            Population = 64747319,
            Languages = [new() { Iso6393 = "afr", Name = "Afrikaans" }, new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "nbl", Name = "Southern Ndebele" }, new() { Iso6393 = "nso", Name = "Northern Sotho" }, new() { Iso6393 = "sot", Name = "Southern Sotho" }, new() { Iso6393 = "ssw", Name = "Swazi" }, new() { Iso6393 = "tsn", Name = "Tswana" }, new() { Iso6393 = "tso", Name = "Tsonga" }, new() { Iso6393 = "ven", Name = "Venda" }, new() { Iso6393 = "xho", Name = "Xhosa" }, new() { Iso6393 = "zul", Name = "Zulu" }],
            Currencies = [new() { Code = "ZAR", Name = "South African rand", Symbol = "R" }],
            Borders = ["BWA", "LSO", "MOZ", "NAM", "SWZ", "ZWE"],
            Landlocked = false,
            Area = new() { Kilometers = 1221037, Miles = 471444.8 },
            Coordinates = new() { Lat = -29, Lng = 24 },
            CallingCodes = ["27"],
            Tlds = [".za"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "South African", M = "South African" },
                ["fra"] = new() { F = "Sud-africaine", M = "Sud-africain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "South Georgia",
                Official = "South Georgia and the South Sandwich Islands",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "South Georgia", Official = "South Georgia and the South Sandwich Islands" },
                },
            },
            Codes = new() { Alpha2 = "GS", Alpha3 = "SGS", Ccn3 = "239", Cioc = "" },
            Capitals = [new() { Name = "King Edward Point" }],
            Flag = new()
            {
                Emoji = "🇬🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/gs.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gs.svg",
            },
            Region = "Antarctic",
            Subregion = "",
            Population = 30,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "SHP", Name = "Saint Helena pound", Symbol = "£" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 3903, Miles = 1507 },
            Coordinates = new() { Lat = -54.5, Lng = -37 },
            CallingCodes = ["500"],
            Tlds = [".gs"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "South Georgian South Sandwich Islander", M = "South Georgian South Sandwich Islander" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "South Korea",
                Official = "Republic of Korea",
                Alternates = ["Korea, Republic of", "남한", "남조선"],
                Native = new()
                {
                    ["kor"] = new() { Common = "한국", Official = "대한민국" },
                },
            },
            Codes = new() { Alpha2 = "KR", Alpha3 = "KOR", Ccn3 = "410", Cioc = "KOR" },
            Capitals = [new() { Name = "Seoul" }],
            Flag = new()
            {
                Emoji = "🇰🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/kr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/kr.svg",
            },
            Region = "Asia",
            Subregion = "Eastern Asia",
            Population = 51684564,
            Languages = [new() { Iso6393 = "kor", Name = "Korean" }],
            Currencies = [new() { Code = "KRW", Name = "South Korean won", Symbol = "₩" }],
            Borders = ["PRK"],
            Landlocked = false,
            Area = new() { Kilometers = 100210, Miles = 38691.3 },
            Coordinates = new() { Lat = 37, Lng = 127.5 },
            CallingCodes = ["82"],
            Tlds = [".kr", ".한국"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "South Korean", M = "South Korean" },
                ["fra"] = new() { F = "Sud-coréenne", M = "Sud-coréen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "South Sudan",
                Official = "Republic of South Sudan",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "South Sudan", Official = "Republic of South Sudan" },
                },
            },
            Codes = new() { Alpha2 = "SS", Alpha3 = "SSD", Ccn3 = "728", Cioc = "" },
            Capitals = [new() { Name = "Juba" }],
            Flag = new()
            {
                Emoji = "🇸🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/ss.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ss.svg",
            },
            Region = "Africa",
            Subregion = "Middle Africa",
            Population = 12188788,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "SSP", Name = "South Sudanese pound", Symbol = "£" }],
            Borders = ["CAF", "COD", "ETH", "KEN", "SDN", "UGA"],
            Landlocked = true,
            Area = new() { Kilometers = 619745, Miles = 239284.8 },
            Coordinates = new() { Lat = 7, Lng = 30 },
            CallingCodes = ["211"],
            Tlds = [".ss"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "South Sudanese", M = "South Sudanese" },
                ["fra"] = new() { F = "Sud-Soudanaise", M = "Sud-Soudanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Spain",
                Official = "Kingdom of Spain",
                Alternates = ["Reino de España"],
                Native = new()
                {
                    ["spa"] = new() { Common = "España", Official = "Reino de España" },
                },
            },
            Codes = new() { Alpha2 = "ES", Alpha3 = "ESP", Ccn3 = "724", Cioc = "ESP" },
            Capitals = [new() { Name = "Madrid" }],
            Flag = new()
            {
                Emoji = "🇪🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/es.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/es.svg",
            },
            Region = "Europe",
            Subregion = "Southern Europe",
            Population = 49355143,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["AND", "FRA", "GIB", "PRT", "MAR"],
            Landlocked = false,
            Area = new() { Kilometers = 505992, Miles = 195364.5 },
            Coordinates = new() { Lat = 40, Lng = -4 },
            CallingCodes = ["34"],
            Tlds = [".es"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Spanish", M = "Spanish" },
                ["fra"] = new() { F = "Espagnole", M = "Espagnol" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Sri Lanka",
                Official = "Democratic Socialist Republic of Sri Lanka",
                Alternates = ["ilaṅkai"],
                Native = new()
                {
                    ["sin"] = new() { Common = "ශ්‍රී ලංකාව", Official = "ශ්‍රී ලංකා ප්‍රජාතාන්ත්‍රික සමාජවාදී ජනරජය" },
                    ["tam"] = new() { Common = "இலங்கை", Official = "இலங்கை சனநாயக சோசலிசக் குடியரசு" },
                },
            },
            Codes = new() { Alpha2 = "LK", Alpha3 = "LKA", Ccn3 = "144", Cioc = "SRI" },
            Capitals = [new() { Name = "Colombo" }],
            Flag = new()
            {
                Emoji = "🇱🇰",
                UrlPng = "https://flags.restcountries.com/v5/w640/lk.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/lk.svg",
            },
            Region = "Asia",
            Subregion = "Southern Asia",
            Population = 21756000,
            Languages = [new() { Iso6393 = "sin", Name = "Sinhala" }, new() { Iso6393 = "tam", Name = "Tamil" }],
            Currencies = [new() { Code = "LKR", Name = "Sri Lankan rupee", Symbol = "Rs රු" }],
            Borders = ["IND"],
            Landlocked = false,
            Area = new() { Kilometers = 65610, Miles = 25332.2 },
            Coordinates = new() { Lat = 7, Lng = 81 },
            CallingCodes = ["94"],
            Tlds = [".lk", ".இலங்கை", ".ලංකා"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Sri Lankan", M = "Sri Lankan" },
                ["fra"] = new() { F = "Sri-lankaise", M = "Sri-lankais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Sudan",
                Official = "Republic of the Sudan",
                Alternates = ["Jumhūrīyat as-Sūdān"],
                Native = new()
                {
                    ["ara"] = new() { Common = "السودان", Official = "جمهورية السودان" },
                    ["eng"] = new() { Common = "Sudan", Official = "Republic of the Sudan" },
                },
            },
            Codes = new() { Alpha2 = "SD", Alpha3 = "SDN", Ccn3 = "729", Cioc = "SUD" },
            Capitals = [new() { Name = "Khartoum" }],
            Flag = new()
            {
                Emoji = "🇸🇩",
                UrlPng = "https://flags.restcountries.com/v5/w640/sd.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sd.svg",
            },
            Region = "Africa",
            Subregion = "Northern Africa",
            Population = 51662147,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }, new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "SDG", Name = "Sudanese pound", Symbol = "PT" }],
            Borders = ["CAF", "TCD", "EGY", "ERI", "ETH", "LBY", "SSD"],
            Landlocked = false,
            Area = new() { Kilometers = 1886068, Miles = 728214.6 },
            Coordinates = new() { Lat = 15, Lng = 30 },
            CallingCodes = ["249"],
            Tlds = [".sd"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Sudanese", M = "Sudanese" },
                ["fra"] = new() { F = "Soudanaise", M = "Soudanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Suriname",
                Official = "Republic of Suriname",
                Alternates = ["Sarnam", "Sranangron", "Republiek Suriname"],
                Native = new()
                {
                    ["nld"] = new() { Common = "Suriname", Official = "Republiek Suriname" },
                },
            },
            Codes = new() { Alpha2 = "SR", Alpha3 = "SUR", Ccn3 = "740", Cioc = "SUR" },
            Capitals = [new() { Name = "Paramaribo" }],
            Flag = new()
            {
                Emoji = "🇸🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/sr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sr.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 639850,
            Languages = [new() { Iso6393 = "nld", Name = "Dutch" }],
            Currencies = [new() { Code = "SRD", Name = "Surinamese dollar", Symbol = "$" }],
            Borders = ["BRA", "GUF", "GUY"],
            Landlocked = false,
            Area = new() { Kilometers = 163820, Miles = 63251.2 },
            Coordinates = new() { Lat = 4, Lng = -56 },
            CallingCodes = ["597"],
            Tlds = [".sr"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Surinamer", M = "Surinamer" },
                ["fra"] = new() { F = "Surinamaise", M = "Surinamais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Svalbard and Jan Mayen",
                Official = "Svalbard og Jan Mayen",
                Alternates = ["Svalbard and Jan Mayen Islands"],
                Native = new()
                {
                    ["nor"] = new() { Common = "Svalbard og Jan Mayen", Official = "Svalbard og Jan Mayen" },
                },
            },
            Codes = new() { Alpha2 = "SJ", Alpha3 = "SJM", Ccn3 = "744", Cioc = "" },
            Capitals = [new() { Name = "Longyearbyen" }],
            Flag = new()
            {
                Emoji = "🇸🇯",
                UrlPng = "https://flags.restcountries.com/v5/w640/sj.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sj.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 2562,
            Languages = [new() { Iso6393 = "nor", Name = "Norwegian" }],
            Currencies = [new() { Code = "NOK", Name = "krone", Symbol = "kr" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = -1, Miles = -0.4 },
            Coordinates = new() { Lat = 78, Lng = 20 },
            CallingCodes = ["4779"],
            Tlds = [".sj"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Norwegian", M = "Norwegian" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Sweden",
                Official = "Kingdom of Sweden",
                Alternates = ["Konungariket Sverige"],
                Native = new()
                {
                    ["swe"] = new() { Common = "Sverige", Official = "Konungariket Sverige" },
                },
            },
            Codes = new() { Alpha2 = "SE", Alpha3 = "SWE", Ccn3 = "752", Cioc = "SWE" },
            Capitals = [new() { Name = "Stockholm" }],
            Flag = new()
            {
                Emoji = "🇸🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/se.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/se.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 10596620,
            Languages = [new() { Iso6393 = "swe", Name = "Swedish" }],
            Currencies = [new() { Code = "SEK", Name = "Swedish krona", Symbol = "kr" }],
            Borders = ["FIN", "NOR"],
            Landlocked = false,
            Area = new() { Kilometers = 450295, Miles = 173859.8 },
            Coordinates = new() { Lat = 62, Lng = 15 },
            CallingCodes = ["46"],
            Tlds = [".se"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Swedish", M = "Swedish" },
                ["fra"] = new() { F = "Suédoise", M = "Suédois" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Switzerland",
                Official = "Swiss Confederation",
                Alternates = ["Schweiz", "Suisse", "Svizzera", "Svizra"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Suisse", Official = "Confédération suisse" },
                    ["gsw"] = new() { Common = "Schweiz", Official = "Schweizerische Eidgenossenschaft" },
                    ["ita"] = new() { Common = "Svizzera", Official = "Confederazione Svizzera" },
                    ["roh"] = new() { Common = "Svizra", Official = "Confederaziun svizra" },
                },
            },
            Codes = new() { Alpha2 = "CH", Alpha3 = "CHE", Ccn3 = "756", Cioc = "SUI" },
            Capitals = [new() { Name = "Bern" }],
            Flag = new()
            {
                Emoji = "🇨🇭",
                UrlPng = "https://flags.restcountries.com/v5/w640/ch.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ch.svg",
            },
            Region = "Europe",
            Subregion = "Western Europe",
            Population = 9092436,
            Languages = [new() { Iso6393 = "fra", Name = "French" }, new() { Iso6393 = "gsw", Name = "Swiss German" }, new() { Iso6393 = "ita", Name = "Italian" }, new() { Iso6393 = "roh", Name = "Romansh" }],
            Currencies = [new() { Code = "CHF", Name = "Swiss franc", Symbol = "Fr." }],
            Borders = ["AUT", "FRA", "ITA", "LIE", "DEU"],
            Landlocked = true,
            Area = new() { Kilometers = 41284, Miles = 15939.8 },
            Coordinates = new() { Lat = 47, Lng = 8 },
            CallingCodes = ["41"],
            Tlds = [".ch"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Swiss", M = "Swiss" },
                ["fra"] = new() { F = "Suisse", M = "Suisse" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Syria",
                Official = "Syrian Arab Republic",
                Alternates = ["Al-Jumhūrīyah Al-ʻArabīyah As-Sūrīyah"],
                Native = new()
                {
                    ["ara"] = new() { Common = "سوريا", Official = "الجمهورية العربية السورية" },
                },
            },
            Codes = new() { Alpha2 = "SY", Alpha3 = "SYR", Ccn3 = "760", Cioc = "SYR" },
            Capitals = [new() { Name = "Damascus" }],
            Flag = new()
            {
                Emoji = "🇸🇾",
                UrlPng = "https://flags.restcountries.com/v5/w640/sy.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/sy.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 25620427,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "SYP", Name = "Syrian pound", Symbol = "£" }],
            Borders = ["IRQ", "ISR", "JOR", "LBN", "TUR"],
            Landlocked = false,
            Area = new() { Kilometers = 185180, Miles = 71498.4 },
            Coordinates = new() { Lat = 35, Lng = 38 },
            CallingCodes = ["963"],
            Tlds = [".sy", "سوريا."],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Syrian", M = "Syrian" },
                ["fra"] = new() { F = "Syrienne", M = "Syrien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "São Tomé and Príncipe",
                Official = "Democratic Republic of São Tomé and Príncipe",
                Alternates = ["Sao Tome and Principe", "República Democrática de São Tomé e Príncipe"],
                Native = new()
                {
                    ["por"] = new() { Common = "São Tomé e Príncipe", Official = "República Democrática do São Tomé e Príncipe" },
                },
            },
            Codes = new() { Alpha2 = "ST", Alpha3 = "STP", Ccn3 = "678", Cioc = "STP" },
            Capitals = [new() { Name = "São Tomé" }],
            Flag = new()
            {
                Emoji = "🇸🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/st.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/st.svg",
            },
            Region = "Africa",
            Subregion = "Middle Africa",
            Population = 240254,
            Languages = [new() { Iso6393 = "por", Name = "Portuguese" }],
            Currencies = [new() { Code = "STN", Name = "São Tomé and Príncipe dobra", Symbol = "Db" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 964, Miles = 372.2 },
            Coordinates = new() { Lat = 1, Lng = 7 },
            CallingCodes = ["239"],
            Tlds = [".st"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Sao Tomean", M = "Sao Tomean" },
                ["fra"] = new() { F = "Santoméenne", M = "Santoméen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Taiwan",
                Official = "Republic of China (Taiwan)",
                Alternates = ["Táiwān", "Republic of China", "中華民國", "Zhōnghuá Mínguó", "Chinese Taipei"],
                Native = new()
                {
                    ["zho"] = new() { Common = "台灣", Official = "中華民國" },
                },
            },
            Codes = new() { Alpha2 = "TW", Alpha3 = "TWN", Ccn3 = "158", Cioc = "TPE" },
            Capitals = [new() { Name = "Taipei" }],
            Flag = new()
            {
                Emoji = "🇹🇼",
                UrlPng = "https://flags.restcountries.com/v5/w640/tw.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tw.svg",
            },
            Region = "Asia",
            Subregion = "Eastern Asia",
            Population = 23400000,
            Languages = [new() { Iso6393 = "zho", Name = "Chinese" }],
            Currencies = [new() { Code = "TWD", Name = "New Taiwan dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 36193, Miles = 13974.2 },
            Coordinates = new() { Lat = 23.5, Lng = 121 },
            CallingCodes = ["886"],
            Tlds = [".tw", ".台灣", ".台湾"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Taiwanese", M = "Taiwanese" },
                ["fra"] = new() { F = "Taïwanaise", M = "Taïwanais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Tajikistan",
                Official = "Republic of Tajikistan",
                Alternates = ["Toçikiston", "Ҷумҳурии Тоҷикистон", "Çumhuriyi Toçikiston"],
                Native = new()
                {
                    ["rus"] = new() { Common = "Таджикистан", Official = "Республика Таджикистан" },
                    ["tgk"] = new() { Common = "Тоҷикистон", Official = "Ҷумҳурии Тоҷикистон" },
                },
            },
            Codes = new() { Alpha2 = "TJ", Alpha3 = "TJK", Ccn3 = "762", Cioc = "TJK" },
            Capitals = [new() { Name = "Dushanbe" }],
            Flag = new()
            {
                Emoji = "🇹🇯",
                UrlPng = "https://flags.restcountries.com/v5/w640/tj.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tj.svg",
            },
            Region = "Asia",
            Subregion = "Central Asia",
            Population = 10786734,
            Languages = [new() { Iso6393 = "rus", Name = "Russian" }, new() { Iso6393 = "tgk", Name = "Tajik" }],
            Currencies = [new() { Code = "TJS", Name = "Tajikistani somoni", Symbol = "ЅМ" }],
            Borders = ["AFG", "CHN", "KGZ", "UZB"],
            Landlocked = true,
            Area = new() { Kilometers = 143100, Miles = 55251.2 },
            Coordinates = new() { Lat = 39, Lng = 71 },
            CallingCodes = ["992"],
            Tlds = [".tj"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Tadzhik", M = "Tadzhik" },
                ["fra"] = new() { F = "Tadjike", M = "Tadjike" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Tanzania",
                Official = "United Republic of Tanzania",
                Alternates = ["Tanzania, United Republic of", "Jamhuri ya Muungano wa Tanzania"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Tanzania", Official = "United Republic of Tanzania" },
                    ["swa"] = new() { Common = "Tanzania", Official = "Jamhuri ya Muungano wa Tanzania" },
                },
            },
            Codes = new() { Alpha2 = "TZ", Alpha3 = "TZA", Ccn3 = "834", Cioc = "TAN" },
            Capitals = [new() { Name = "Dodoma" }],
            Flag = new()
            {
                Emoji = "🇹🇿",
                UrlPng = "https://flags.restcountries.com/v5/w640/tz.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tz.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 70545865,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "swa", Name = "Swahili" }],
            Currencies = [new() { Code = "TZS", Name = "Tanzanian shilling", Symbol = "Sh" }],
            Borders = ["BDI", "COD", "KEN", "MWI", "MOZ", "RWA", "UGA", "ZMB"],
            Landlocked = false,
            Area = new() { Kilometers = 945087, Miles = 364900 },
            Coordinates = new() { Lat = -6, Lng = 35 },
            CallingCodes = ["255"],
            Tlds = [".tz"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Tanzanian", M = "Tanzanian" },
                ["fra"] = new() { F = "Tanzanienne", M = "Tanzanien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Thailand",
                Official = "Kingdom of Thailand",
                Alternates = ["Prathet", "Thai", "ราชอาณาจักรไทย", "Ratcha Anachak Thai"],
                Native = new()
                {
                    ["tha"] = new() { Common = "ประเทศไทย", Official = "ราชอาณาจักรไทย" },
                },
            },
            Codes = new() { Alpha2 = "TH", Alpha3 = "THA", Ccn3 = "764", Cioc = "THA" },
            Capitals = [new() { Name = "Bangkok" }],
            Flag = new()
            {
                Emoji = "🇹🇭",
                UrlPng = "https://flags.restcountries.com/v5/w640/th.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/th.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 71619863,
            Languages = [new() { Iso6393 = "tha", Name = "Thai" }],
            Currencies = [new() { Code = "THB", Name = "Thai baht", Symbol = "฿" }],
            Borders = ["MMR", "KHM", "LAO", "MYS"],
            Landlocked = false,
            Area = new() { Kilometers = 513120, Miles = 198116.7 },
            Coordinates = new() { Lat = 15, Lng = 100 },
            CallingCodes = ["66"],
            Tlds = [".th", ".ไทย"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Thai", M = "Thai" },
                ["fra"] = new() { F = "Thaïlandaise", M = "Thaïlandais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Timor-Leste",
                Official = "Democratic Republic of Timor-Leste",
                Alternates = ["East Timor", "Timor", "República Democrática de Timor-Leste", "Repúblika Demokrátika Timór-Leste", "Timór Lorosa'e", "Timor Lorosae"],
                Native = new()
                {
                    ["por"] = new() { Common = "Timor-Leste", Official = "República Democrática de Timor-Leste" },
                    ["tet"] = new() { Common = "Timór-Leste", Official = "Repúblika Demokrátika Timór-Leste" },
                },
            },
            Codes = new() { Alpha2 = "TL", Alpha3 = "TLS", Ccn3 = "626", Cioc = "TLS" },
            Capitals = [new() { Name = "Dili" }],
            Flag = new()
            {
                Emoji = "🇹🇱",
                UrlPng = "https://flags.restcountries.com/v5/w640/tl.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tl.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 1418517,
            Languages = [new() { Iso6393 = "por", Name = "Portuguese" }, new() { Iso6393 = "tet", Name = "Tetum" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = ["IDN"],
            Landlocked = false,
            Area = new() { Kilometers = 14874, Miles = 5742.9 },
            Coordinates = new() { Lat = -8.83333333, Lng = 125.91666666 },
            CallingCodes = ["670"],
            Tlds = [".tl"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "East Timorese", M = "East Timorese" },
                ["fra"] = new() { F = "Est-timoraise", M = "Est-timorais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Togo",
                Official = "Togolese Republic",
                Alternates = ["Togolese", "République Togolaise"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Togo", Official = "République togolaise" },
                },
            },
            Codes = new() { Alpha2 = "TG", Alpha3 = "TGO", Ccn3 = "768", Cioc = "TOG" },
            Capitals = [new() { Name = "Lomé" }],
            Flag = new()
            {
                Emoji = "🇹🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/tg.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tg.svg",
            },
            Region = "Africa",
            Subregion = "Western Africa",
            Population = 8591626,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XOF", Name = "West African CFA franc", Symbol = "Fr" }],
            Borders = ["BEN", "BFA", "GHA"],
            Landlocked = false,
            Area = new() { Kilometers = 56785, Miles = 21924.8 },
            Coordinates = new() { Lat = 8, Lng = 1.16666666 },
            CallingCodes = ["228"],
            Tlds = [".tg"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Togolese", M = "Togolese" },
                ["fra"] = new() { F = "Togolaise", M = "Togolais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Tokelau",
                Official = "Tokelau",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Tokelau", Official = "Tokelau" },
                    ["smo"] = new() { Common = "Tokelau", Official = "Tokelau" },
                    ["tkl"] = new() { Common = "Tokelau", Official = "Tokelau" },
                },
            },
            Codes = new() { Alpha2 = "TK", Alpha3 = "TKL", Ccn3 = "772", Cioc = "" },
            Capitals = [new() { Name = "Fakaofo" }],
            Flag = new()
            {
                Emoji = "🇹🇰",
                UrlPng = "https://flags.restcountries.com/v5/w640/tk.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tk.svg",
            },
            Region = "Oceania",
            Subregion = "Polynesia",
            Population = 1893,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "smo", Name = "Samoan" }, new() { Iso6393 = "tkl", Name = "Tokelauan" }],
            Currencies = [new() { Code = "NZD", Name = "New Zealand dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 12, Miles = 4.6 },
            Coordinates = new() { Lat = -9, Lng = -172 },
            CallingCodes = ["690"],
            Tlds = [".tk"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Tokelauan", M = "Tokelauan" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Tonga",
                Official = "Kingdom of Tonga",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Tonga", Official = "Kingdom of Tonga" },
                    ["ton"] = new() { Common = "Tonga", Official = "Kingdom of Tonga" },
                },
            },
            Codes = new() { Alpha2 = "TO", Alpha3 = "TON", Ccn3 = "776", Cioc = "TGA" },
            Capitals = [new() { Name = "Nuku'alofa" }],
            Flag = new()
            {
                Emoji = "🇹🇴",
                UrlPng = "https://flags.restcountries.com/v5/w640/to.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/to.svg",
            },
            Region = "Oceania",
            Subregion = "Polynesia",
            Population = 103742,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "ton", Name = "Tongan" }],
            Currencies = [new() { Code = "TOP", Name = "Tongan paʻanga", Symbol = "T$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 747, Miles = 288.4 },
            Coordinates = new() { Lat = -20, Lng = -175 },
            CallingCodes = ["676"],
            Tlds = [".to"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Tongan", M = "Tongan" },
                ["fra"] = new() { F = "Tonguienne", M = "Tonguien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Trinidad and Tobago",
                Official = "Republic of Trinidad and Tobago",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Trinidad and Tobago", Official = "Republic of Trinidad and Tobago" },
                },
            },
            Codes = new() { Alpha2 = "TT", Alpha3 = "TTO", Ccn3 = "780", Cioc = "TTO" },
            Capitals = [new() { Name = "Port of Spain" }],
            Flag = new()
            {
                Emoji = "🇹🇹",
                UrlPng = "https://flags.restcountries.com/v5/w640/tt.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tt.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 1367764,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "TTD", Name = "Trinidad and Tobago dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 5130, Miles = 1980.7 },
            Coordinates = new() { Lat = 11, Lng = -61 },
            CallingCodes = ["1868"],
            Tlds = [".tt"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Trinidadian", M = "Trinidadian" },
                ["fra"] = new() { F = "Trinidadienne", M = "Trinidadien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Tunisia",
                Official = "Tunisian Republic",
                Alternates = ["Republic of Tunisia", "al-Jumhūriyyah at-Tūnisiyyah"],
                Native = new()
                {
                    ["ara"] = new() { Common = "تونس", Official = "الجمهورية التونسية" },
                },
            },
            Codes = new() { Alpha2 = "TN", Alpha3 = "TUN", Ccn3 = "788", Cioc = "TUN" },
            Capitals = [new() { Name = "Tunis" }],
            Flag = new()
            {
                Emoji = "🇹🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/tn.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tn.svg",
            },
            Region = "Africa",
            Subregion = "Northern Africa",
            Population = 12348573,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "TND", Name = "Tunisian dinar", Symbol = "د.ت" }],
            Borders = ["DZA", "LBY"],
            Landlocked = false,
            Area = new() { Kilometers = 163610, Miles = 63170.1 },
            Coordinates = new() { Lat = 34, Lng = 9 },
            CallingCodes = ["216"],
            Tlds = [".tn"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Tunisian", M = "Tunisian" },
                ["fra"] = new() { F = "Tunisienne", M = "Tunisien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Turkmenistan",
                Official = "Turkmenistan",
                Alternates = [],
                Native = new()
                {
                    ["rus"] = new() { Common = "Туркмения", Official = "Туркменистан" },
                    ["tuk"] = new() { Common = "Türkmenistan", Official = "Türkmenistan" },
                },
            },
            Codes = new() { Alpha2 = "TM", Alpha3 = "TKM", Ccn3 = "795", Cioc = "TKM" },
            Capitals = [new() { Name = "Ashgabat" }],
            Flag = new()
            {
                Emoji = "🇹🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/tm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tm.svg",
            },
            Region = "Asia",
            Subregion = "Central Asia",
            Population = 7618847,
            Languages = [new() { Iso6393 = "rus", Name = "Russian" }, new() { Iso6393 = "tuk", Name = "Turkmen" }],
            Currencies = [new() { Code = "TMT", Name = "Turkmenistan manat", Symbol = "m" }],
            Borders = ["AFG", "IRN", "KAZ", "UZB"],
            Landlocked = true,
            Area = new() { Kilometers = 488100, Miles = 188456.4 },
            Coordinates = new() { Lat = 40, Lng = 60 },
            CallingCodes = ["993"],
            Tlds = [".tm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Turkmen", M = "Turkmen" },
                ["fra"] = new() { F = "Turkmène", M = "Turkmène" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Turks and Caicos Islands",
                Official = "Turks and Caicos Islands",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Turks and Caicos Islands", Official = "Turks and Caicos Islands" },
                },
            },
            Codes = new() { Alpha2 = "TC", Alpha3 = "TCA", Ccn3 = "796", Cioc = "" },
            Capitals = [new() { Name = "Cockburn Town" }],
            Flag = new()
            {
                Emoji = "🇹🇨",
                UrlPng = "https://flags.restcountries.com/v5/w640/tc.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tc.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 46855,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 948, Miles = 366 },
            Coordinates = new() { Lat = 21.75, Lng = -71.58333333 },
            CallingCodes = ["1649"],
            Tlds = [".tc"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Turks and Caicos Islander", M = "Turks and Caicos Islander" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Tuvalu",
                Official = "Tuvalu",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Tuvalu", Official = "Tuvalu" },
                    ["tvl"] = new() { Common = "Tuvalu", Official = "Tuvalu" },
                },
            },
            Codes = new() { Alpha2 = "TV", Alpha3 = "TUV", Ccn3 = "798", Cioc = "TUV" },
            Capitals = [new() { Name = "Funafuti" }],
            Flag = new()
            {
                Emoji = "🇹🇻",
                UrlPng = "https://flags.restcountries.com/v5/w640/tv.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tv.svg",
            },
            Region = "Oceania",
            Subregion = "Polynesia",
            Population = 9492,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "tvl", Name = "Tuvaluan" }],
            Currencies = [new() { Code = "AUD", Name = "Australian dollar", Symbol = "$" }, new() { Code = "TVD", Name = "Tuvaluan dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 26, Miles = 10 },
            Coordinates = new() { Lat = -8, Lng = 178 },
            CallingCodes = ["688"],
            Tlds = [".tv"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Tuvaluan", M = "Tuvaluan" },
                ["fra"] = new() { F = "Tuvaluane", M = "Tuvaluan" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Türkiye",
                Official = "Republic of Türkiye",
                Alternates = ["Turkiye", "Republic of Turkey", "Türkiye Cumhuriyeti"],
                Native = new()
                {
                    ["tur"] = new() { Common = "Türkiye", Official = "Türkiye Cumhuriyeti" },
                },
            },
            Codes = new() { Alpha2 = "TR", Alpha3 = "TUR", Ccn3 = "792", Cioc = "TUR" },
            Capitals = [new() { Name = "Ankara" }],
            Flag = new()
            {
                Emoji = "🇹🇷",
                UrlPng = "https://flags.restcountries.com/v5/w640/tr.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/tr.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 85878556,
            Languages = [new() { Iso6393 = "tur", Name = "Turkish" }],
            Currencies = [new() { Code = "TRY", Name = "Turkish lira", Symbol = "₺" }],
            Borders = ["ARM", "AZE", "BGR", "GEO", "GRC", "IRN", "IRQ", "SYR"],
            Landlocked = false,
            Area = new() { Kilometers = 783562, Miles = 302534.9 },
            Coordinates = new() { Lat = 39, Lng = 35 },
            CallingCodes = ["90"],
            Tlds = [".tr"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Turkish", M = "Turkish" },
                ["fra"] = new() { F = "Turque", M = "Turc" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Uganda",
                Official = "Republic of Uganda",
                Alternates = ["Jamhuri ya Uganda"],
                Native = new()
                {
                    ["eng"] = new() { Common = "Uganda", Official = "Republic of Uganda" },
                    ["swa"] = new() { Common = "Uganda", Official = "Republic of Uganda" },
                },
            },
            Codes = new() { Alpha2 = "UG", Alpha3 = "UGA", Ccn3 = "800", Cioc = "UGA" },
            Capitals = [new() { Name = "Kampala" }],
            Flag = new()
            {
                Emoji = "🇺🇬",
                UrlPng = "https://flags.restcountries.com/v5/w640/ug.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ug.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 51384894,
            Languages = [new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "swa", Name = "Swahili" }],
            Currencies = [new() { Code = "UGX", Name = "Ugandan shilling", Symbol = "Sh" }],
            Borders = ["COD", "KEN", "RWA", "SSD", "TZA"],
            Landlocked = true,
            Area = new() { Kilometers = 241550, Miles = 93262.9 },
            Coordinates = new() { Lat = 1, Lng = 32 },
            CallingCodes = ["256"],
            Tlds = [".ug"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Ugandan", M = "Ugandan" },
                ["fra"] = new() { F = "Ougandaise", M = "Ougandais" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Ukraine",
                Official = "Ukraine",
                Alternates = ["Ukrayina"],
                Native = new()
                {
                    ["ukr"] = new() { Common = "Україна", Official = "Україна" },
                },
            },
            Codes = new() { Alpha2 = "UA", Alpha3 = "UKR", Ccn3 = "804", Cioc = "UKR" },
            Capitals = [new() { Name = "Kyiv" }],
            Flag = new()
            {
                Emoji = "🇺🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/ua.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ua.svg",
            },
            Region = "Europe",
            Subregion = "Eastern Europe",
            Population = 38980376,
            Languages = [new() { Iso6393 = "ukr", Name = "Ukrainian" }],
            Currencies = [new() { Code = "UAH", Name = "Ukrainian hryvnia", Symbol = "₴" }],
            Borders = ["BLR", "HUN", "MDA", "POL", "ROU", "RUS", "SVK"],
            Landlocked = false,
            Area = new() { Kilometers = 603500, Miles = 233012.6 },
            Coordinates = new() { Lat = 49, Lng = 32 },
            CallingCodes = ["380"],
            Tlds = [".ua", ".укр"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Ukrainian", M = "Ukrainian" },
                ["fra"] = new() { F = "Ukrainienne", M = "Ukrainien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "United Arab Emirates",
                Official = "United Arab Emirates",
                Alternates = ["UAE", "Emirates"],
                Native = new()
                {
                    ["ara"] = new() { Common = "الإمارات", Official = "الإمارات العربية المتحدة" },
                },
            },
            Codes = new() { Alpha2 = "AE", Alpha3 = "ARE", Ccn3 = "784", Cioc = "UAE" },
            Capitals = [new() { Name = "Abu Dhabi" }],
            Flag = new()
            {
                Emoji = "🇦🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/ae.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ae.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 11513149,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "AED", Name = "United Arab Emirates dirham", Symbol = "د.إ" }],
            Borders = ["OMN", "SAU"],
            Landlocked = false,
            Area = new() { Kilometers = 83600, Miles = 32278.1 },
            Coordinates = new() { Lat = 24, Lng = 54 },
            CallingCodes = ["971"],
            Tlds = [".ae", "امارات."],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Emirati", M = "Emirati" },
                ["fra"] = new() { F = "Emirienne", M = "Emirien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "United Kingdom",
                Official = "United Kingdom of Great Britain and Northern Ireland",
                Alternates = ["UK", "Great Britain"],
                Native = new()
                {
                    ["eng"] = new() { Common = "United Kingdom", Official = "United Kingdom of Great Britain and Northern Ireland" },
                },
            },
            Codes = new() { Alpha2 = "GB", Alpha3 = "GBR", Ccn3 = "826", Cioc = "GBR" },
            Capitals = [new() { Name = "London" }],
            Flag = new()
            {
                Emoji = "🇬🇧",
                UrlPng = "https://flags.restcountries.com/v5/w640/gb.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/gb.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 69487000,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "GBP", Name = "British pound", Symbol = "£" }],
            Borders = ["IRL"],
            Landlocked = false,
            Area = new() { Kilometers = 242900, Miles = 93784.2 },
            Coordinates = new() { Lat = 54, Lng = -2 },
            CallingCodes = ["44"],
            Tlds = [".uk"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "British", M = "British" },
                ["fra"] = new() { F = "Britannique", M = "Britannique" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "United States",
                Official = "United States of America",
                Alternates = ["USA"],
                Native = new()
                {
                    ["eng"] = new() { Common = "United States", Official = "United States of America" },
                },
            },
            Codes = new() { Alpha2 = "US", Alpha3 = "USA", Ccn3 = "840", Cioc = "USA" },
            Capitals = [new() { Name = "Washington D.C." }],
            Flag = new()
            {
                Emoji = "🇺🇸",
                UrlPng = "https://flags.restcountries.com/v5/w640/us.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/us.svg",
            },
            Region = "Americas",
            Subregion = "North America",
            Population = 341784857,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = ["CAN", "MEX"],
            Landlocked = false,
            Area = new() { Kilometers = 9372610, Miles = 3618783.5 },
            Coordinates = new() { Lat = 38, Lng = -97 },
            CallingCodes = ["1"],
            Tlds = [".us"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "American", M = "American" },
                ["fra"] = new() { F = "Américaine", M = "Américain" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "United States Minor Outlying Islands",
                Official = "United States Minor Outlying Islands",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "United States Minor Outlying Islands", Official = "United States Minor Outlying Islands" },
                },
            },
            Codes = new() { Alpha2 = "UM", Alpha3 = "UMI", Ccn3 = "581", Cioc = "" },
            Capitals = [],
            Flag = new()
            {
                Emoji = "🇺🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/um.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/um.svg",
            },
            Region = "Americas",
            Subregion = "North America",
            Population = 300,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 34.2, Miles = 13.2 },
            Coordinates = new() { Lat = 19.3, Lng = 166.633333 },
            CallingCodes = ["268"],
            Tlds = [".us"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "American Islander", M = "American Islander" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "United States Virgin Islands",
                Official = "Virgin Islands of the United States",
                Alternates = ["Virgin Islands, U.S."],
                Native = new()
                {
                    ["eng"] = new() { Common = "United States Virgin Islands", Official = "Virgin Islands of the United States" },
                },
            },
            Codes = new() { Alpha2 = "VI", Alpha3 = "VIR", Ccn3 = "850", Cioc = "ISV" },
            Capitals = [new() { Name = "Charlotte Amalie" }],
            Flag = new()
            {
                Emoji = "🇻🇮",
                UrlPng = "https://flags.restcountries.com/v5/w640/vi.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/vi.svg",
            },
            Region = "Americas",
            Subregion = "Caribbean",
            Population = 103792,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "USD", Name = "United States dollar", Symbol = "$" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 347, Miles = 134 },
            Coordinates = new() { Lat = 18.35, Lng = -64.933333 },
            CallingCodes = ["1340"],
            Tlds = [".vi"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Virgin Islander", M = "Virgin Islander" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Uruguay",
                Official = "Oriental Republic of Uruguay",
                Alternates = ["República Oriental del Uruguay"],
                Native = new()
                {
                    ["spa"] = new() { Common = "Uruguay", Official = "República Oriental del Uruguay" },
                },
            },
            Codes = new() { Alpha2 = "UY", Alpha3 = "URY", Ccn3 = "858", Cioc = "URU" },
            Capitals = [new() { Name = "Montevideo" }],
            Flag = new()
            {
                Emoji = "🇺🇾",
                UrlPng = "https://flags.restcountries.com/v5/w640/uy.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/uy.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 3384688,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "UYU", Name = "Uruguayan peso", Symbol = "$" }],
            Borders = ["ARG", "BRA"],
            Landlocked = false,
            Area = new() { Kilometers = 181034, Miles = 69897.6 },
            Coordinates = new() { Lat = -33, Lng = -56 },
            CallingCodes = ["598"],
            Tlds = [".uy"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Uruguayan", M = "Uruguayan" },
                ["fra"] = new() { F = "Uruguayenne", M = "Uruguayen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Uzbekistan",
                Official = "Republic of Uzbekistan",
                Alternates = ["O‘zbekiston Respublikasi", "Ўзбекистон Республикаси"],
                Native = new()
                {
                    ["rus"] = new() { Common = "Узбекистан", Official = "Республика Узбекистан" },
                    ["uzb"] = new() { Common = "O‘zbekiston", Official = "O'zbekiston Respublikasi" },
                },
            },
            Codes = new() { Alpha2 = "UZ", Alpha3 = "UZB", Ccn3 = "860", Cioc = "UZB" },
            Capitals = [new() { Name = "Tashkent" }],
            Flag = new()
            {
                Emoji = "🇺🇿",
                UrlPng = "https://flags.restcountries.com/v5/w640/uz.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/uz.svg",
            },
            Region = "Asia",
            Subregion = "Central Asia",
            Population = 37053428,
            Languages = [new() { Iso6393 = "rus", Name = "Russian" }, new() { Iso6393 = "uzb", Name = "Uzbek" }],
            Currencies = [new() { Code = "UZS", Name = "Uzbekistani soʻm", Symbol = "so'm" }],
            Borders = ["AFG", "KAZ", "KGZ", "TJK", "TKM"],
            Landlocked = true,
            Area = new() { Kilometers = 447400, Miles = 172742 },
            Coordinates = new() { Lat = 41, Lng = 64 },
            CallingCodes = ["998"],
            Tlds = [".uz"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Uzbekistani", M = "Uzbekistani" },
                ["fra"] = new() { F = "Ouzbèke", M = "Ouzbèke" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Vanuatu",
                Official = "Republic of Vanuatu",
                Alternates = ["Ripablik blong Vanuatu", "République de Vanuatu"],
                Native = new()
                {
                    ["bis"] = new() { Common = "Vanuatu", Official = "Ripablik blong Vanuatu" },
                    ["eng"] = new() { Common = "Vanuatu", Official = "Republic of Vanuatu" },
                    ["fra"] = new() { Common = "Vanuatu", Official = "République de Vanuatu" },
                },
            },
            Codes = new() { Alpha2 = "VU", Alpha3 = "VUT", Ccn3 = "548", Cioc = "VAN" },
            Capitals = [new() { Name = "Port Vila" }],
            Flag = new()
            {
                Emoji = "🇻🇺",
                UrlPng = "https://flags.restcountries.com/v5/w640/vu.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/vu.svg",
            },
            Region = "Oceania",
            Subregion = "Melanesia",
            Population = 335169,
            Languages = [new() { Iso6393 = "bis", Name = "Bislama" }, new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "VUV", Name = "Vanuatu vatu", Symbol = "Vt" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 12189, Miles = 4706.2 },
            Coordinates = new() { Lat = -16, Lng = 167 },
            CallingCodes = ["678"],
            Tlds = [".vu"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Ni-Vanuatu", M = "Ni-Vanuatu" },
                ["fra"] = new() { F = "Vanuatuane", M = "Vanuatuan" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Vatican City",
                Official = "Vatican City State",
                Alternates = ["Holy See (Vatican City State)", "Vatican", "Stato della Città del Vaticano"],
                Native = new()
                {
                    ["ita"] = new() { Common = "Vaticano", Official = "Stato della Città del Vaticano" },
                    ["lat"] = new() { Common = "Vaticanæ", Official = "Status Civitatis Vaticanæ" },
                },
            },
            Codes = new() { Alpha2 = "VA", Alpha3 = "VAT", Ccn3 = "336", Cioc = "" },
            Capitals = [new() { Name = "Vatican City" }],
            Flag = new()
            {
                Emoji = "🇻🇦",
                UrlPng = "https://flags.restcountries.com/v5/w640/va.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/va.svg",
            },
            Region = "Europe",
            Subregion = "Southern Europe",
            Population = 882,
            Languages = [new() { Iso6393 = "ita", Name = "Italian" }, new() { Iso6393 = "lat", Name = "Latin" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = ["ITA"],
            Landlocked = true,
            Area = new() { Kilometers = 0.44, Miles = 0.2 },
            Coordinates = new() { Lat = 41.9, Lng = 12.45 },
            CallingCodes = ["3906698", "379"],
            Tlds = [".va"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Vatican", M = "Vatican" },
                ["fra"] = new() { F = "Vaticane", M = "Vatican" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Venezuela",
                Official = "Bolivarian Republic of Venezuela",
                Alternates = ["Venezuela, Bolivarian Republic of", "República Bolivariana de Venezuela"],
                Native = new()
                {
                    ["spa"] = new() { Common = "Venezuela", Official = "República Bolivariana de Venezuela" },
                },
            },
            Codes = new() { Alpha2 = "VE", Alpha3 = "VEN", Ccn3 = "862", Cioc = "VEN" },
            Capitals = [new() { Name = "Caracas" }],
            Flag = new()
            {
                Emoji = "🇻🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/ve.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ve.svg",
            },
            Region = "Americas",
            Subregion = "South America",
            Population = 28516896,
            Languages = [new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "VES", Name = "Venezuelan bolívar soberano", Symbol = "Bs.S." }],
            Borders = ["BRA", "COL", "GUY"],
            Landlocked = false,
            Area = new() { Kilometers = 916445, Miles = 353841.2 },
            Coordinates = new() { Lat = 8, Lng = -66 },
            CallingCodes = ["58"],
            Tlds = [".ve"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Venezuelan", M = "Venezuelan" },
                ["fra"] = new() { F = "Vénézuélienne", M = "Vénézuélien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Vietnam",
                Official = "Socialist Republic of Vietnam",
                Alternates = ["Cộng hòa Xã hội chủ nghĩa Việt Nam", "Viet Nam"],
                Native = new()
                {
                    ["vie"] = new() { Common = "Việt Nam", Official = "Cộng hòa xã hội chủ nghĩa Việt Nam" },
                },
            },
            Codes = new() { Alpha2 = "VN", Alpha3 = "VNM", Ccn3 = "704", Cioc = "VIE" },
            Capitals = [new() { Name = "Hanoi" }],
            Flag = new()
            {
                Emoji = "🇻🇳",
                UrlPng = "https://flags.restcountries.com/v5/w640/vn.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/vn.svg",
            },
            Region = "Asia",
            Subregion = "South-Eastern Asia",
            Population = 101598527,
            Languages = [new() { Iso6393 = "vie", Name = "Vietnamese" }],
            Currencies = [new() { Code = "VND", Name = "Vietnamese đồng", Symbol = "₫" }],
            Borders = ["KHM", "CHN", "LAO"],
            Landlocked = false,
            Area = new() { Kilometers = 331212, Miles = 127881.6 },
            Coordinates = new() { Lat = 16.16666666, Lng = 107.83333333 },
            CallingCodes = ["84"],
            Tlds = [".vn"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Vietnamese", M = "Vietnamese" },
                ["fra"] = new() { F = "Vietnamienne", M = "Vietnamien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Wallis and Futuna",
                Official = "Territory of the Wallis and Futuna Islands",
                Alternates = ["Territoire des îles Wallis et Futuna"],
                Native = new()
                {
                    ["fra"] = new() { Common = "Wallis et Futuna", Official = "Territoire des îles Wallis et Futuna" },
                },
            },
            Codes = new() { Alpha2 = "WF", Alpha3 = "WLF", Ccn3 = "876", Cioc = "" },
            Capitals = [new() { Name = "Mata-Utu" }],
            Flag = new()
            {
                Emoji = "🇼🇫",
                UrlPng = "https://flags.restcountries.com/v5/w640/wf.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/wf.svg",
            },
            Region = "Oceania",
            Subregion = "Polynesia",
            Population = 11500,
            Languages = [new() { Iso6393 = "fra", Name = "French" }],
            Currencies = [new() { Code = "XPF", Name = "CFP franc", Symbol = "₣" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 142, Miles = 54.8 },
            Coordinates = new() { Lat = -13.3, Lng = -176.2 },
            CallingCodes = ["681"],
            Tlds = [".wf"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Wallis and Futuna Islander", M = "Wallis and Futuna Islander" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Western Sahara",
                Official = "Sahrawi Arab Democratic Republic",
                Alternates = ["Taneẓroft Tutrimt"],
                Native = new()
                {
                    ["ber"] = new() { Common = "Western Sahara", Official = "Sahrawi Arab Democratic Republic" },
                    ["mey"] = new() { Common = "الصحراء الغربية", Official = "الجمهورية العربية الصحراوية الديمقراطية" },
                    ["spa"] = new() { Common = "Sahara Occidental", Official = "República Árabe Saharaui Democrática" },
                },
            },
            Codes = new() { Alpha2 = "EH", Alpha3 = "ESH", Ccn3 = "732", Cioc = "" },
            Capitals = [new() { Name = "El Aaiún" }],
            Flag = new()
            {
                Emoji = "🇪🇭",
                UrlPng = "https://flags.restcountries.com/v5/w640/eh.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/eh.svg",
            },
            Region = "Africa",
            Subregion = "Northern Africa",
            Population = 612000,
            Languages = [new() { Iso6393 = "ber", Name = "Berber" }, new() { Iso6393 = "mey", Name = "Hassaniya" }, new() { Iso6393 = "spa", Name = "Spanish" }],
            Currencies = [new() { Code = "DZD", Name = "Algerian dinar", Symbol = "دج" }, new() { Code = "MAD", Name = "Moroccan dirham", Symbol = "DH" }, new() { Code = "MRU", Name = "Mauritanian ouguiya", Symbol = "UM" }],
            Borders = ["DZA", "MRT", "MAR"],
            Landlocked = false,
            Area = new() { Kilometers = 266000, Miles = 102703.1 },
            Coordinates = new() { Lat = 24.5, Lng = -13 },
            CallingCodes = ["2125288", "2125289"],
            Tlds = [".eh"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Sahrawi", M = "Sahrawi" },
                ["fra"] = new() { F = "", M = "" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Yemen",
                Official = "Republic of Yemen",
                Alternates = ["Yemeni Republic", "al-Jumhūriyyah al-Yamaniyyah"],
                Native = new()
                {
                    ["ara"] = new() { Common = "اليمن", Official = "الجمهورية اليمنية" },
                },
            },
            Codes = new() { Alpha2 = "YE", Alpha3 = "YEM", Ccn3 = "887", Cioc = "YEM" },
            Capitals = [new() { Name = "Sana'a" }],
            Flag = new()
            {
                Emoji = "🇾🇪",
                UrlPng = "https://flags.restcountries.com/v5/w640/ye.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ye.svg",
            },
            Region = "Asia",
            Subregion = "Western Asia",
            Population = 41773878,
            Languages = [new() { Iso6393 = "ara", Name = "Arabic" }],
            Currencies = [new() { Code = "YER", Name = "Yemeni rial", Symbol = "﷼" }],
            Borders = ["OMN", "SAU"],
            Landlocked = false,
            Area = new() { Kilometers = 527968, Miles = 203849.5 },
            Coordinates = new() { Lat = 15, Lng = 48 },
            CallingCodes = ["967"],
            Tlds = [".ye"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Yemeni", M = "Yemeni" },
                ["fra"] = new() { F = "Yéménite", M = "Yéménite" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Zambia",
                Official = "Republic of Zambia",
                Alternates = [],
                Native = new()
                {
                    ["eng"] = new() { Common = "Zambia", Official = "Republic of Zambia" },
                },
            },
            Codes = new() { Alpha2 = "ZM", Alpha3 = "ZMB", Ccn3 = "894", Cioc = "ZAM" },
            Capitals = [new() { Name = "Lusaka" }],
            Flag = new()
            {
                Emoji = "🇿🇲",
                UrlPng = "https://flags.restcountries.com/v5/w640/zm.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/zm.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 21913874,
            Languages = [new() { Iso6393 = "eng", Name = "English" }],
            Currencies = [new() { Code = "ZMW", Name = "Zambian kwacha", Symbol = "ZK" }],
            Borders = ["AGO", "BWA", "COD", "MWI", "MOZ", "NAM", "TZA", "ZWE"],
            Landlocked = true,
            Area = new() { Kilometers = 752612, Miles = 290585 },
            Coordinates = new() { Lat = -15, Lng = 30 },
            CallingCodes = ["260"],
            Tlds = [".zm"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Zambian", M = "Zambian" },
                ["fra"] = new() { F = "Zambienne", M = "Zambien" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Zimbabwe",
                Official = "Republic of Zimbabwe",
                Alternates = [],
                Native = new()
                {
                    ["bwg"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["eng"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["kck"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["khi"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["ndc"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["nde"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["nya"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["sna"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["sot"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["toi"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["tsn"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["tso"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["ven"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["xho"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                    ["zib"] = new() { Common = "Zimbabwe", Official = "Republic of Zimbabwe" },
                },
            },
            Codes = new() { Alpha2 = "ZW", Alpha3 = "ZWE", Ccn3 = "716", Cioc = "ZIM" },
            Capitals = [new() { Name = "Harare" }],
            Flag = new()
            {
                Emoji = "🇿🇼",
                UrlPng = "https://flags.restcountries.com/v5/w640/zw.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/zw.svg",
            },
            Region = "Africa",
            Subregion = "Eastern Africa",
            Population = 16950795,
            Languages = [new() { Iso6393 = "bwg", Name = "Chibarwe" }, new() { Iso6393 = "eng", Name = "English" }, new() { Iso6393 = "kck", Name = "Kalanga" }, new() { Iso6393 = "khi", Name = "Khoisan" }, new() { Iso6393 = "ndc", Name = "Ndau" }, new() { Iso6393 = "nde", Name = "Northern Ndebele" }, new() { Iso6393 = "nya", Name = "Chewa" }, new() { Iso6393 = "sna", Name = "Shona" }, new() { Iso6393 = "sot", Name = "Sotho" }, new() { Iso6393 = "toi", Name = "Tonga" }, new() { Iso6393 = "tsn", Name = "Tswana" }, new() { Iso6393 = "tso", Name = "Tsonga" }, new() { Iso6393 = "ven", Name = "Venda" }, new() { Iso6393 = "xho", Name = "Xhosa" }, new() { Iso6393 = "zib", Name = "Zimbabwean Sign Language" }],
            Currencies = [new() { Code = "BWP", Name = "Botswana pula", Symbol = "P" }, new() { Code = "CNY", Name = "Chinese yuan", Symbol = "¥" }, new() { Code = "EUR", Name = "Euro", Symbol = "€" }, new() { Code = "GBP", Name = "British pound", Symbol = "£" }, new() { Code = "INR", Name = "Indian rupee", Symbol = "₹" }, new() { Code = "JPY", Name = "Japanese yen", Symbol = "¥" }, new() { Code = "USD", Name = "United States dollar", Symbol = "$" }, new() { Code = "ZAR", Name = "South African rand", Symbol = "Rs" }, new() { Code = "ZWB", Name = "Zimbabwean bonds", Symbol = "$" }],
            Borders = ["BWA", "MOZ", "ZAF", "ZMB"],
            Landlocked = true,
            Area = new() { Kilometers = 390757, Miles = 150872.1 },
            Coordinates = new() { Lat = -20, Lng = 30 },
            CallingCodes = ["263"],
            Tlds = [".zw"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Zimbabwean", M = "Zimbabwean" },
                ["fra"] = new() { F = "Zimbabwéenne", M = "Zimbabwéen" },
            },
        },
        new Country
        {
            Names = new()
            {
                Common = "Åland Islands",
                Official = "Åland Islands",
                Alternates = ["Aaland", "Aland", "Ahvenanmaa"],
                Native = new()
                {
                    ["swe"] = new() { Common = "Åland", Official = "Landskapet Åland" },
                },
            },
            Codes = new() { Alpha2 = "AX", Alpha3 = "ALA", Ccn3 = "248", Cioc = "" },
            Capitals = [new() { Name = "Mariehamn" }],
            Flag = new()
            {
                Emoji = "🇦🇽",
                UrlPng = "https://flags.restcountries.com/v5/w640/ax.png",
                UrlSvg = "https://flags.restcountries.com/v5/svg/ax.svg",
            },
            Region = "Europe",
            Subregion = "Northern Europe",
            Population = 30344,
            Languages = [new() { Iso6393 = "swe", Name = "Swedish" }],
            Currencies = [new() { Code = "EUR", Name = "Euro", Symbol = "€" }],
            Borders = [],
            Landlocked = false,
            Area = new() { Kilometers = 1580, Miles = 610 },
            Coordinates = new() { Lat = 60.116667, Lng = 19.9 },
            CallingCodes = ["35818"],
            Tlds = [".ax"],
            Demonyms = new()
            {
                ["eng"] = new() { F = "Ålandish", M = "Ålandish" },
                ["fra"] = new() { F = "Ålandaise", M = "Ålandais" },
            },
        },
    ];
}
