using SPTarkov.Server.Core.Models.Spt.Mod;

namespace EasyMounting;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.maschine.EasyMounting";
    public string Name { get; init; } = "EasyMounting";
    public string Author { get; init; } = "maschine";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("3.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/maschine34675/EasyMounting";
    public string License { get; init; } = "MIT";
}
