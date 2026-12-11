using System;

namespace AppraisalGuideOpener;

/// <summary>
/// Appraisal Guide Opener: when the magnifying glass is used on an item that
/// has an appraisal guide, opens the matching guide document if the player
/// owns it, and closes it again when the inspection ends.
/// </summary>
public sealed class ModEntry : IMod
{
    internal const string ModId = "appraisal_guide_opener";

    internal static bool Enabled { get; private set; }

    internal static ModLog Log { get; private set; }

    public void Init(ModManifest manifest)
    {
        Log = new ModLog(manifest);
        try
        {
            Settings.Initialize();
        }
        catch (Exception ex)
        {
            Log.Error("Could not initialize settings: " + ex);
        }
    }

    public void OnEnable()
    {
        if (Enabled)
        {
            return;
        }

        Enabled = true;
        Log.Log("Appraisal Guide Opener enabled.");
    }

    public void OnDisable()
    {
        if (Enabled)
        {
            GuideOpener.CloseOpenedGuide();
        }

        Enabled = false;
        Log.Log("Appraisal Guide Opener disabled.");
    }
}
