using SPTarkov.Server.Core.Models.Spt.Mod;

namespace Kipperworks.GunsmithBarters;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.solethia.gunsmithbarters";
    public string Name { get; init; } = "GunsmithBarters";
    public string Author { get; init; } = "Solethia";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new(ModInfo.Version);
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://forge.sp-tarkov.com/mod/1963/gunsmith-barters";
    public bool HasPrepatcher { get; init; } = false;
    public string License { get; init; } = "MIT";
    
}
