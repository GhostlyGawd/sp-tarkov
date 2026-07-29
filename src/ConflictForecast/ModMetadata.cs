using SPTarkov.Server.Core.Models.Spt.Mod;

namespace ConflictForecast;

public sealed record ModMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "com.ghostlygawd.conflictforecast";

    public override string Name { get; init; } = "Conflict Forecast";

    public override string Author { get; init; } = "GhostlyGawd";

    public override List<string>? Contributors { get; init; }

    public override SemanticVersioning.Version Version { get; init; } = new("0.1.0");

    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");

    public override List<string>? Incompatibilities { get; init; }

    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }

    public override string? Url { get; init; }

    public override bool? IsBundleMod { get; init; }

    public override string License { get; init; } = "UNLICENSED";
}
