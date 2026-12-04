using System.Text.Json;

namespace TheSingularityWorkshop.raWWar.ContractTests;

internal static class CampaignZeroContractsChecks
{
    public static void Run(Action<bool, string> check)
    {
        using var campaign = JsonDocument.Parse(File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "data", "campaigns", "imperial-summons.json")));
        using var atlas = JsonDocument.Parse(File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "data", "faction-political-atlas.json")));

        var root = campaign.RootElement;
        var political = atlas.RootElement;
        check(root.GetProperty("schemaVersion").GetString() == "raWWar.campaign-seed.v1",
            "Imperial Summons remains on its declared campaign-seed contract");
        check(root.GetProperty("id").GetString() == "campaign.imperial-summons" &&
              root.GetProperty("status").GetString() == "authored-opening-seed",
            "Campaign Zero identifies Imperial Summons as an authored opening seed, not a completed campaign");

        var canon = root.GetProperty("pinnedCanon");
        check(canon.GetProperty("majorFactionCount").GetInt32() == 13 &&
              canon.GetProperty("galaxyScale").GetString() == "millions-of-worlds" &&
              canon.GetProperty("warpPreparation").GetString() == "days" &&
              canon.GetProperty("activeWarExists").GetBoolean(),
            "Campaign seed retains the established galactic scale, thirteen factions, warp preparation, and active war");

        var entities = root.GetProperty("authoredEntities").EnumerateArray().ToArray();
        var entityIds = entities.Select(x => x.GetProperty("id").GetString()!).ToHashSet(StringComparer.Ordinal);
        check(entityIds.Count == entities.Length,
            "Imperial Summons authored entity identities are unique");

        var events = root.GetProperty("eventSequence").EnumerateArray()
            .OrderBy(x => x.GetProperty("sequence").GetInt32()).ToArray();
        var sequenceIsContiguous = events.Select((item, index) =>
            item.GetProperty("sequence").GetInt32() == index + 1).All(x => x);
        check(events.Length >= 7 && sequenceIsContiguous,
            "Imperial Summons opening events form a contiguous ordered sequence");
        var referencesResolve = events.All(item =>
            entityIds.Contains(item.GetProperty("location").GetString()!) &&
            item.GetProperty("actors").EnumerateArray()
                .All(actor => entityIds.Contains(actor.GetString()!)));
        check(referencesResolve,
            "Every campaign opening event references declared actors and locations");

        var refusal = events.SingleOrDefault(x =>
            x.GetProperty("id").GetString() == "event.commander-refusal-execution");
        check(refusal.ValueKind == JsonValueKind.Object &&
              refusal.GetProperty("condition").GetString() == "commander-refuses-to-comply",
            "The established refusal consequence remains an explicit conditional event");

        var unresolved = root.GetProperty("unresolvedCanon").EnumerateArray()
            .Select(x => x.GetString()!).ToHashSet(StringComparer.Ordinal);
        check(unresolved.Contains("imperial-capital-world-name-and-spatial-address") &&
              unresolved.Contains("summons-motive-and-political-crisis") &&
              unresolved.Contains("which-of-the-thirteen-factions-the-commander-leads") &&
              unresolved.Contains("current-war-origin-belligerents-objectives-and-fronts"),
            "Campaign seed preserves creator-owned unknowns instead of inventing names, motives, or war origins");

        var activity = root.GetProperty("worldActivity");
        check(activity.GetProperty("populationCount").ValueKind == JsonValueKind.Null &&
              activity.GetProperty("namedCivilianActors").GetArrayLength() == 0,
            "Ambient civilian life does not fabricate a population count or named canon characters");

        var authority = political.GetProperty("authority");
        var politicalCanon = authority.GetProperty("canon");
        var factions = political.GetProperty("factions").EnumerateArray().ToArray();
        var positions = factions.Select(x => x.GetProperty("alignmentPosition").GetInt32()).ToArray();
        check(politicalCanon.GetProperty("majorFactionCount").GetInt32() == 13 &&
              factions.Length == 13 && positions.Order().SequenceEqual(Enumerable.Range(1, 13)),
            "Political atlas preserves exactly thirteen uniquely ordered major-faction positions");
        check(!politicalCanon.GetProperty("hiddenAlignmentOrder").GetProperty("playerVisible").GetBoolean() &&
              !politicalCanon.GetProperty("hiddenAlignmentOrder").GetProperty("moralityScale").GetBoolean(),
            "Faction alignment remains hidden from the player and is not a morality scale");
        check(factions.All(x =>
                x.GetProperty("profileStatus").GetString() == "candidate-working-profile" &&
                x.GetProperty("meaningfulOppositionToEmpressWill").GetBoolean()),
            "Faction working profiles remain candidates while preserving meaningful opposition");
    }
}
