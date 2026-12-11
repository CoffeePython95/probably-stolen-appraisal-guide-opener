using System;
using HarmonyLib;

namespace AppraisalGuideOpener;

/// <summary>
/// Harmony patches applied automatically by the game's loader.
/// </summary>

// The magnifying glass targets INSPECTABLE_TAG items and calls OnInspectItem.
// Close a guide left open by the previous inspection, then after the game has
// built the inspection panel, open the related guide if the player owns it.
[HarmonyPatch(typeof(InspectionUIManager), "OnInspectItem", new Type[] { typeof(GameItem) })]
internal static class InspectItemPatch
{
    [HarmonyPrefix]
    internal static void Prefix()
    {
        if (!ModEntry.Enabled)
        {
            return;
        }

        PatchGuard.Safe("close previous appraisal guide", GuideOpener.CloseOpenedGuide);
    }

    [HarmonyPostfix]
    internal static void Postfix(GameItem gameItem)
    {
        if (!ModEntry.Enabled || !Settings.Enabled)
        {
            return;
        }

        PatchGuard.Safe("open appraisal guide", () => GuideOpener.OpenFor(gameItem));
    }
}

// Inspection ends (close button, appraisal finished, or a confront starts):
// the auto-opened document should not linger on screen.
[HarmonyPatch(typeof(InspectionUIManager), "CloseUI")]
internal static class CloseInspectionPatch
{
    [HarmonyPostfix]
    internal static void Postfix()
    {
        if (!ModEntry.Enabled)
        {
            return;
        }

        PatchGuard.Safe("close appraisal guide with inspection", GuideOpener.CloseOpenedGuide);
    }
}

// The confront panel can close on its own, for example when the client is
// dismissed or shot. Close the guide with it.
[HarmonyPatch(typeof(InspectionUIManager), "CloseConfrontPanel")]
internal static class CloseConfrontPanelPatch
{
    [HarmonyPostfix]
    internal static void Postfix()
    {
        if (!ModEntry.Enabled)
        {
            return;
        }

        PatchGuard.Safe("close appraisal guide with confront panel", GuideOpener.CloseOpenedGuide);
    }
}

internal static class PatchGuard
{
    internal static void Safe(string context, Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            try
            {
                ModEntry.Log?.Warning("Patch '" + context + "' failed: " + ex);
            }
            catch
            {
                // Never let logging itself throw.
            }
        }
    }
}
