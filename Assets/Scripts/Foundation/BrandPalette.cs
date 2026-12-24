using UnityEngine;

namespace HalaManopoly.Foundation
{
    /// <summary>
    /// Central brand color tokens for HALA MANOPOLY.
    /// UI systems should reference these values instead of hardcoding colors.
    /// </summary>
    [CreateAssetMenu(fileName = "HM_BrandPalette", menuName = "HALA MANOPOLY/Brand Palette")]
    public sealed class BrandPalette : ScriptableObject
    {
        [Header("Core surfaces")]
        public Color deepCharcoal = Hex("#111111");
        public Color smokyBlack = Hex("#191817");
        public Color darkBronze = Hex("#33251C");

        [Header("Accents")]
        public Color mutedPremiumOrange = Hex("#C56B2D");
        public Color metallicGold = Hex("#C6A15B");

        [Header("Text")]
        public Color warmWhite = Hex("#F4F0E8");
        public Color secondaryText = Hex("#B8B1A7");

        private static Color Hex(string value)
        {
            ColorUtility.TryParseHtmlString(value, out var color);
            return color;
        }
    }
}
