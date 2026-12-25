using UnityEngine;

namespace HalaManopoly.Foundation
{
    /// <summary>Single source of truth for the approved charcoal, orange and gold identity.</summary>
    public static class HalaDesignTokens
    {
        public static readonly Color DeepCharcoal = Color32(15, 15, 16);
        public static readonly Color SmokyBlack = Color32(25, 24, 23);
        public static readonly Color DarkBronze = Color32(51, 37, 28);
        public static readonly Color MutedOrange = Color32(197, 107, 45);
        public static readonly Color MetallicGold = Color32(198, 161, 91);
        public static readonly Color WarmWhite = Color32(244, 240, 232);
        public static readonly Color SecondaryText = Color32(184, 177, 167);
        public static readonly Color Divider = new Color32(255, 255, 255, 22);
        public static readonly Color Overlay = new Color32(0, 0, 0, 204);

        public const string ArabicFontFamily = "Cairo";
        public const bool RightToLeftByDefault = true;
        public const int ReferenceWidth = 1080;
        public const int ReferenceHeight = 1920;

        private static Color Color32(byte r, byte g, byte b)
        {
            return new Color32(r, g, b, 255);
        }
    }
}