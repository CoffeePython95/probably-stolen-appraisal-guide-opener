using System;
using System.Collections.Generic;

namespace AppraisalGuideOpener;

/// <summary>
/// Finds an owned guide document and opens it through the game's normal item
/// activation path, so vanilla and modded guides both show their own UI. Keeps
/// a close action for the opened document so it can follow the inspection.
/// </summary>
internal static class GuideOpener
{
    private static Func<bool> closeOpenedGuide;
    private static string openedGuideId;

    internal static void OpenFor(GameItem inspected)
    {
        string guideId = GuideCatalog.FindGuideItemId(inspected);
        if (string.IsNullOrEmpty(guideId) || EmporiumEntry.Instance == null)
        {
            return;
        }

        List<GameItem> ownedItems = EmporiumEntry.Instance.GetAllOwnedItems();
        GameItem blockedGuide = null;

        for (int i = 0; i < ownedItems.Count; i++)
        {
            GameItem item = ownedItems[i];
            if (item == null || !string.Equals(item.identifier, guideId, StringComparison.Ordinal))
            {
                continue;
            }

            if (item.MayActivateSlotItem() && item.CanActivateSlotItem())
            {
                GuideWindowTracker tracker = new GuideWindowTracker();
                item.ActivateSlotItem();
                closeOpenedGuide = tracker.FindOpenedWindows();
                openedGuideId = guideId;
                ModEntry.Log?.Log("Opened guide '" + guideId + "' for inspected item '" + (inspected.identifier ?? "?") + "'.");
                return;
            }

            blockedGuide = item;
        }

        if (blockedGuide != null)
        {
            ModEntry.Log?.Warning("Guide '" + guideId + "' is owned but cannot be opened right now.");
        }
        else if (PlayerStore.HasInstance && PlayerStore.Instance.devMode)
        {
            ModEntry.Log?.Log("No owned guide '" + guideId + "' for inspected item '" + (inspected.identifier ?? "?") + "'.");
        }
    }

    /// <summary>
    /// Closes the document opened for the current inspection, if it is still
    /// visible. Called when the inspection ends, a new one starts, or the
    /// player confronts the buyer and closes the confront panel.
    /// </summary>
    internal static void CloseOpenedGuide()
    {
        Func<bool> close = closeOpenedGuide;
        string guideId = openedGuideId;
        closeOpenedGuide = null;
        openedGuideId = null;

        if (close == null)
        {
            return;
        }

        try
        {
            if (close())
            {
                ModEntry.Log?.Log("Closed guide '" + guideId + "' with the inspection.");
            }
        }
        catch (Exception ex)
        {
            ModEntry.Log?.Warning("Could not close guide '" + guideId + "': " + ex.Message);
        }
    }
}
