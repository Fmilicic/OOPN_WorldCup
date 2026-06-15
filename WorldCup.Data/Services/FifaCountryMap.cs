namespace WorldCup.Data.Services;

internal static class FifaCountryMap
{
    private static readonly IReadOnlyDictionary<string, string> Countries =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["ARG"] = "Argentina",
            ["AUS"] = "Australia",
            ["BEL"] = "Belgium",
            ["BRA"] = "Brazil",
            ["COL"] = "Colombia",
            ["CRC"] = "Costa_Rica",
            ["CRO"] = "Croatia",
            ["DEN"] = "Denmark",
            ["EGY"] = "Egypt",
            ["ENG"] = "England",
            ["ESP"] = "Spain",
            ["FRA"] = "France",
            ["GER"] = "Germany",
            ["IRN"] = "Iran",
            ["ISL"] = "Iceland",
            ["JPN"] = "Japan",
            ["KOR"] = "South_Korea",
            ["KSA"] = "Saudi_Arabia",
            ["MAR"] = "Morocco",
            ["MEX"] = "Mexico",
            ["NGA"] = "Nigeria",
            ["PAN"] = "Panama",
            ["PER"] = "Peru",
            ["POL"] = "Poland",
            ["POR"] = "Portugal",
            ["RUS"] = "Russia",
            ["SEN"] = "Senegal",
            ["SRB"] = "Serbia",
            ["SUI"] = "Switzerland",
            ["SWE"] = "Sweden",
            ["TUN"] = "Tunisia",
            ["URU"] = "Uruguay"
        };

    public static bool TryGetCountry(string fifaCode, out string slug) =>
        Countries.TryGetValue(fifaCode, out slug!);
}
