using UnityEngine;

namespace _Game.Code.Extensions
{
    public static class ColorExtensions
    {
        public static float SqrMagnitude(this Color color1, Color color2)
        {
            return Mathf.Pow(color1.r - color2.r, 2) + 
                   Mathf.Pow(color1.g - color2.g, 2) +
                   Mathf.Pow(color1.b - color2.b, 2);
        }
    }
}