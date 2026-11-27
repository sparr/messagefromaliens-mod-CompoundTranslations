using BepInEx.Bootstrap;
using BepInEx.Configuration;
using UnityEngine;

namespace CompoundTranslations
{
    // Interface Tweaks' setting that shows a glyph's label only while the mouse is over it.
    // While it is on, a run's translation shows only while the mouse is over the run or its
    // label, and is not set aside for the glyphs' own labels on hover.
    internal static class HoverOnly
    {
        private const string InterfaceTweaksGuid = "sparr.messagefromaliens.interfacetweaks";

        private static ConfigEntry<bool> entry;
        // The last frame the setting was looked up without being found.
        private static int missedFrame = -1;

        internal static bool On
        {
            get
            {
                if (entry == null && missedFrame != Time.frameCount)
                {
                    // Looked up again each frame until found, since Interface Tweaks may load
                    // after this mod.
                    missedFrame = Time.frameCount;
                    if (Chainloader.PluginInfos.TryGetValue(InterfaceTweaksGuid, out var info) && info.Instance != null)
                    {
                        info.Instance.Config.TryGetEntry("Labels", "HoverOnly", out entry);
                    }
                }
                return entry != null && entry.Value;
            }
        }
    }
}
