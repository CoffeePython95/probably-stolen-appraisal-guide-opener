namespace AppraisalGuideOpener;

/// <summary>
/// Mod settings exposed through the game's ModConfig system.
/// </summary>
internal static class Settings
{
    private static ConfigEntry<bool> enabled;

    internal static void Initialize()
    {
        ModConfig config = ModHelper.GetConfig(ModEntry.ModId);
        enabled = config.Define(
            "enabled",
            true,
            "Guides",
            () => "Open appraisal guides",
            () => "When you use the magnifying glass on an item, open its appraisal guide if you own it.");
    }

    internal static bool Enabled => enabled == null || enabled.Value;
}
