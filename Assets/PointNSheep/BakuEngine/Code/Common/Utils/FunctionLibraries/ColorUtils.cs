using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public static class ColorUtils {
        // Basic Colors
        public static readonly Color Red = new Color(1f, 0f, 0f); // #FF0000
        public static readonly Color Green = new Color(0f, 1f, 0f); // #00FF00
        public static readonly Color Blue = new Color(0f, 0f, 1f); // #0000FF
        public static readonly Color Yellow = new Color(1f, 1f, 0f); // #FFFF00
        public static readonly Color Cyan = new Color(0f, 1f, 1f); // #00FFFF
        public static readonly Color Magenta = new Color(1f, 0f, 1f); // #FF00FF

        // Bright Colors
        public static readonly Color Orange = new Color(1f, 0.5f, 0f); // #FF8000
        public static readonly Color Lime = new Color(0.75f, 1f, 0f); // #BFFF00
        public static readonly Color Pink = new Color(1f, 0.75f, 0.8f); // #FFBFCC
        public static readonly Color Teal = new Color(0f, 0.5f, 0.5f); // #008080
        public static readonly Color Purple = new Color(0.5f, 0f, 1f); // #8000FF

        // Pastel Colors
        public static readonly Color PastelRed = new Color(1f, 0.6f, 0.6f); // #FF9999
        public static readonly Color PastelGreen = new Color(0.6f, 1f, 0.6f); // #99FF99
        public static readonly Color PastelBlue = new Color(0.6f, 0.6f, 1f); // #9999FF
        public static readonly Color PastelYellow = new Color(1f, 1f, 0.6f); // #FFFF99
        public static readonly Color PastelPurple = new Color(0.8f, 0.6f, 1f); // #CC99FF

        // Grayscale
        public static readonly Color LightGray = new Color(0.75f, 0.75f, 0.75f); // #BFBFBF
        public static readonly Color DarkGray = new Color(0.25f, 0.25f, 0.25f); // #404040

        // Special Colors
        public static readonly Color Gold = new Color(1f, 0.84f, 0f); // #FFD700
        public static readonly Color Salmon = new Color(1f, 0.55f, 0.41f); // #FF8C69
        public static readonly Color SkyBlue = new Color(0.53f, 0.81f, 0.92f); // #87CEEB

        public static Color WithAlpha(this Color me, float alpha)
        {
            return new Color(me.r, me.g, me.b, alpha);
        }
    }
    
}
