using UnityEngine;

namespace _Game.Code.Generators.Data
{
    public class PixelData
    {
        public PixelData(Color color, int depth, int positionX, int positionZ)
        {
            Color = color;
            Depth = depth;
            PositionX = positionX;
            PositionZ = positionZ;
        }

        public Color Color { get; }
        public int Depth { get; }
        public int PositionX { get; }
        public int PositionZ { get; }
    }
}