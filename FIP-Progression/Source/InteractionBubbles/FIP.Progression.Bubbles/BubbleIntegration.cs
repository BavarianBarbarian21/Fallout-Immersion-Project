using System;
using System.Reflection;
using Verse;

namespace FIP.Progression.Bubbles;

[StaticConstructorOnStartup]
internal static class BubbleIntegration
{
    private static readonly Type Core;
    private static int lastScheme = -1;
    private static bool enabled;
    private static object Settings => Core?.GetField("settings")?.GetValue(null);
    private static FieldInfo SchemeField => Settings?.GetType().GetField("bubbleColorScheme");

    static BubbleIntegration()
    {
        try
        {
            Core = Type.GetType("FIP.Progression.FIPProgressionMod, FIP_Progression", false);
            if (Core == null || SchemeField == null || Core.GetField("BubbleSettingsDrawer") == null)
                throw new MissingFieldException("FIP Progression bubble settings are unavailable.");
            enabled = true;
            Apply();
            if (!enabled) return;
            Core.GetField("BubbleSettingsDrawer").SetValue(null, new Action<Listing_Standard>(DrawSettings));
            Log.Message("[FIP Progression Bubbles] Optional Interaction Bubbles skin initialized; no item-text patches.");
        }
        catch (Exception error) { Disable(error); }
    }

    private static void Disable(Exception error)
    {
        enabled = false;
        Log.Warning("[FIP Progression Bubbles] Optional skin disabled: " + error.GetBaseException().Message);
    }

    private static void Apply()
    {
        if (!enabled) return;
        try
        {
            int scheme = (int)SchemeField.GetValue(Settings) == 1 ? 1 : 0;
            if (lastScheme == scheme) return;
            BubbleTheme.Apply((BubbleColorScheme)scheme);
            lastScheme = scheme;
        }
        catch (Exception error) { Disable(error); }
    }

    private static void DrawSettings(Listing_Standard listing)
    {
        Apply();
        if (!enabled) return;
        listing.Gap();
        listing.Label("Interaction Bubbles — " + "FIP_Bubbles_ColorScheme".Translate());
        DrawOption(listing, 0, "EastCoast");
        DrawOption(listing, 1, "Mojave");
        listing.Label("FIP_Bubbles_ApplyHint".Translate());
    }

    private static void DrawOption(Listing_Standard listing, int scheme, string key)
    {
        if (!enabled || !listing.RadioButton(("FIP_Bubbles_" + key).Translate(), lastScheme == scheme, 0f, ("FIP_Bubbles_" + key + "Description").Translate())) return;
        try
        {
            SchemeField.SetValue(Settings, scheme);
            Apply();
            (Core.GetField("instance")?.GetValue(null) as Mod)?.WriteSettings();
        }
        catch (Exception error) { Disable(error); }
    }
}
