using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Spt.Mod;
using Version = SemanticVersioning.Version;
using Range = SemanticVersioning.Range;

namespace HideoutPosters;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "praedlab.hideoutposters";
    public string Name { get; init; } = "Hideout Posters";
    public string Author { get; init; } = "PraED_TV";
    public List<string> Contributors { get; init; } = new List<string>();
    public Version Version { get; init; } = new Version("0.7.6");
    public Range SptVersion { get; init; } = new Range("~4.1.0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string> Incompatibilities { get; init; } = new List<string>();
    public Dictionary<string, Range> ModDependencies { get; init; } = new Dictionary<string, Range>();
    public string Url { get; init; } = "https://github.com/PraED-lab";
    public string License { get; init; } = "MIT";
}
