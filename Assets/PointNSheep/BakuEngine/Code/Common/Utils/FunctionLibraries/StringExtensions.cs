using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
    public static class StringExtensions
    {
        public static string WithColor(this string str, Color color) =>
            $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{str}</color>";
    }
}