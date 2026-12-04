using TheSingularityWorkshop.raWWar.Campaigns;

namespace TheSingularityWorkshop.raWWar.ContractTests;

internal static class CampaignOpeningSequenceChecks
{
    public static void Run(Action<bool, string> check)
    {
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "data", "campaigns", "imperial-summons.json"));
        var sequence = CampaignOpeningSequence.Load(stream);

        check(sequence.CampaignId == "campaign.imperial-summons" &&
              sequence.Status == "authored-opening-seed",
            "Runtime campaign opening loads the authored Imperial Summons seed without promoting it to a complete campaign");
        check(sequence.Entities.Count == 11 &&
              sequence.Entities["world.imperial-capital"].DisplayName is null &&
              sequence.Entities["location.public-square"].DisplayName is null,
            "Runtime campaign entities preserve unresolved names instead of manufacturing canon");
        check(sequence.Events.Count == 7 &&
              sequence.Events.Select(x => x.Sequence).SequenceEqual(Enumerable.Range(1, 7)),
            "Runtime campaign opening exposes the contiguous authored event sequence");
        check(sequence.Events[1].Actors.SequenceEqual(new[] { "person.player-commander" }) &&
              sequence.Events[1].Location == "location.observation-building",
            "Commander observation remains bound to its authored place and actor references");
        var refusal = sequence.Events.Single(x => x.Id == "event.commander-refusal-execution");
        check(refusal.Type == "conditional-lethal-outcome" &&
              refusal.Condition == "commander-refuses-to-comply",
            "Lethal refusal outcome remains conditional rather than becoming an unconditional scripted event");
        check(sequence.UnresolvedCanon.Contains("summons-motive-and-political-crisis") &&
              sequence.UnresolvedCanon.Contains("imperial-capital-world-name-and-spatial-address"),
            "Runtime campaign view carries unresolved political motive and spatial identity forward");

        check(sequence.Relationships.Count == 3 &&
              sequence.Relationships.Any(x =>
                  x.Id == "rel.observation-overlooks-square" &&
                  x.From == "location.observation-building" &&
                  x.Kind == "overlooks" &&
                  x.To == "location.public-square") &&
              sequence.Relationships.Any(x =>
                  x.Id == "rel.palace-across-square" &&
                  x.From == "location.imperial-palace" &&
                  x.To == "location.public-square"),
            "Runtime campaign view preserves authored spatial and narrative relationships without inventing geometry");

        var relationshipsAreReadOnly = false;
        try
        {
            ((IList<CampaignOpeningRelationship>)sequence.Relationships)[0] =
                new CampaignOpeningRelationship("replacement", "a", "b", "c", "test");
        }
        catch (NotSupportedException)
        {
            relationshipsAreReadOnly = true;
        }
        check(relationshipsAreReadOnly,
            "Runtime campaign relationship collection cannot be mutated by consumers");

        var authoredJson = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "data", "campaigns", "imperial-summons.json"));
        var duplicateRelationshipJson = authoredJson.Replace(
            "\"id\": \"rel.palace-across-square\"",
            "\"id\": \"rel.observation-overlooks-square\"",
            StringComparison.Ordinal);
        var duplicateRelationshipRejected = false;
        try
        {
            using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(duplicateRelationshipJson));
            CampaignOpeningSequence.Load(invalidStream);
        }
        catch (InvalidDataException)
        {
            duplicateRelationshipRejected = true;
        }
        check(duplicateRelationshipRejected,
            "Runtime campaign loader rejects duplicate authored relationship identities");

        var unknownEndpointJson = authoredJson.Replace(
            "\"to\": \"location.public-square\"",
            "\"to\": \"location.unwritten-place\"",
            StringComparison.Ordinal);
        var unknownEndpointRejected = false;
        try
        {
            using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(unknownEndpointJson));
            CampaignOpeningSequence.Load(invalidStream);
        }
        catch (InvalidDataException)
        {
            unknownEndpointRejected = true;
        }
        check(unknownEndpointRejected,
            "Runtime campaign loader rejects relationships that point to undeclared entities");
    }
}
