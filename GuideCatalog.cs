using System;

namespace AppraisalGuideOpener;

/// <summary>
/// Maps an inspected item to the appraisal guide document that explains it.
/// </summary>
internal static class GuideCatalog
{
    // Inspection categories that have a dedicated guide document. Appraisal
    // registry matches are checked first, so a mod can override these.
    private static readonly string[] InspectionTags =
    {
        "CIGARETTE_TAG",
        "PLASMA_CELL_TAG",
        "FOOD_STAMP_TAG",
        "INS_INJECTOR_TAG",
        "RIBWICH_TAG",
        "HAND_TAG",
    };

    private static readonly string[] GuideItemIds =
    {
        "cigarette_guide",
        "fuel_guide",
        "stamp_guide",
        "injector_guide",
        "ribwich_guide",
        "hand_guide",
    };

    internal static string FindGuideItemId(GameItem inspected)
    {
        if (inspected == null)
        {
            return null;
        }

        try
        {
            // Respect the game's appraisal registry (including mod-added types
            // and custom guideItemId values) before falling back to categories.
            AppraisalItemType appraisalType = AppraisalItemRegistry.Find(inspected);
            if (appraisalType != null && !string.IsNullOrEmpty(appraisalType.guideItemId))
            {
                return appraisalType.guideItemId;
            }
        }
        catch (Exception ex)
        {
            ModEntry.Log?.Warning("Could not read the appraisal registry for '" + (inspected.identifier ?? "?") + "': " + ex.Message);
        }

        for (int i = 0; i < InspectionTags.Length; i++)
        {
            if (inspected.IsTag(InspectionTags[i]))
            {
                return GuideItemIds[i];
            }
        }

        return null;
    }
}
