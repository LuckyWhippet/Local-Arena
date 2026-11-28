using System.Text.Json;
using System.Text.Json.Serialization;

namespace MatchCore;

public sealed record BotIdentity(
    [property: JsonPropertyName("steamid")] uint SteamAccountId,
    [property: JsonPropertyName("crosshair_code")] string? CrosshairCode,
    [property: JsonPropertyName("scoreboard_flair")] uint ScoreboardFlair)
{
    public const ulong SteamId64Base = 76561197960265728UL;
    public ulong SteamId64 => SteamId64Base + SteamAccountId;
}

public sealed class BotIdentityCatalog
{
    private readonly IReadOnlyDictionary<string, BotIdentity> _exactIdentities;
    private readonly IReadOnlyDictionary<string, BotIdentity?> _uniqueCaseInsensitiveIdentities;

    private BotIdentityCatalog(
        IReadOnlyDictionary<string, BotIdentity> exactIdentities,
        IReadOnlyDictionary<string, BotIdentity?> uniqueCaseInsensitiveIdentities)
    {
        _exactIdentities = exactIdentities;
        _uniqueCaseInsensitiveIdentities = uniqueCaseInsensitiveIdentities;
    }

    public static BotIdentityCatalog Load(string path)
    {
        var source = Parse(File.ReadAllText(path));
        var identities = new Dictionary<string, BotIdentity>(StringComparer.Ordinal);
        var caseInsensitive = new Dictionary<string, BotIdentity?>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, identity) in source)
        {
            if (string.IsNullOrWhiteSpace(name) || identity.SteamAccountId == 0)
                continue;
            // The merged catalog can legitimately contain the same display
            // name on two accounts; the first entry wins and the name is
            // treated as ambiguous for case-insensitive lookups.
            if (!identities.TryAdd(name, identity))
                continue;
            if (!caseInsensitive.TryAdd(name, identity))
                caseInsensitive[name] = null;
        }
        return new BotIdentityCatalog(identities, caseInsensitive);
    }

    // BotHider 0.7 reads a keyed "players" map where the key is the 32-bit
    // account id and the name lives in player_name. Earlier releases used the
    // player name as the key. Accept both so an older catalog still loads.
    private static Dictionary<string, BotIdentity> Parse(string text)
    {
        using var document = JsonDocument.Parse(text);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("bot_info.json must be an object");

        var identities = new Dictionary<string, BotIdentity>(StringComparer.Ordinal);
        if (root.TryGetProperty("players", out var players) && players.ValueKind == JsonValueKind.Object)
        {
            foreach (var entry in players.EnumerateObject())
            {
                if (entry.Value.ValueKind != JsonValueKind.Object) continue;
                var name = entry.Value.TryGetProperty("player_name", out var nameElement)
                    ? nameElement.GetString()
                    : null;
                if (string.IsNullOrWhiteSpace(name)) continue;
                if (!uint.TryParse(entry.Name, out var accountId) || accountId == 0) continue;
                var crosshair = entry.Value.TryGetProperty("crosshair_code", out var crosshairElement)
                    ? crosshairElement.GetString()
                    : null;
                var flair = entry.Value.TryGetProperty("scoreboard_flair", out var flairElement) &&
                    flairElement.TryGetUInt32(out var value)
                        ? value
                        : 0u;
                identities[name] = new BotIdentity(accountId, crosshair, flair);
            }
            return identities;
        }

        var legacy = JsonSerializer.Deserialize<Dictionary<string, BotIdentity>>(text, MatchJson.Options)
            ?? throw new InvalidDataException("bot_info.json is empty");
        foreach (var (name, identity) in legacy) identities[name] = identity;
        return identities;
    }

    public bool TryGet(string name, out BotIdentity identity)
    {
        if (_exactIdentities.TryGetValue(name, out identity!)) return true;
        if (_uniqueCaseInsensitiveIdentities.TryGetValue(name, out var unique) && unique != null)
        {
            identity = unique;
            return true;
        }
        identity = null!;
        return false;
    }
}
