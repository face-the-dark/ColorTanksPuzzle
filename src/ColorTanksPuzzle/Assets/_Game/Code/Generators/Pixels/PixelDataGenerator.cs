using System;
using System.Collections.Generic;
using _Game.Code.ConfigurationProvider;
using _Game.Code.Configurations.Palettes;
using _Game.Code.Extensions;
using _Game.Code.Generators.Data;
using _Game.Code.Infrastructure.Assets;
using UnityEngine;
using VContainer;

namespace _Game.Code.Generators.Pixels
{
    public class PixelDataGenerator
    {
        private const int SquareLength = 20;

        private readonly IAssetLoadService _assetLoadService;
        private readonly LevelConfigurationProvider _levelConfigurationProvider;

        private readonly List<PixelData> _pixelData = new();

        [Inject]
        public PixelDataGenerator(
            IAssetLoadService assetLoadService,
            LevelConfigurationProvider levelConfigurationProvider)
        {
            _assetLoadService = assetLoadService ?? throw new ArgumentNullException(nameof(assetLoadService));
            _levelConfigurationProvider = levelConfigurationProvider ??
                                          throw new ArgumentNullException(nameof(levelConfigurationProvider));
        }

        public List<PixelData> Generate()
        {
            Palette palette = _assetLoadService.LoadPalette();
            Texture2D resizedTexture = ResizeTexture();

            for (int z = 0; z < SquareLength; z++)
            {
                for (int x = 0; x < SquareLength; x++)
                {
                    Color originalColor = resizedTexture.GetPixel(x, z);
                    Color color = FindClosestColorInPalette(originalColor, palette);
                    int depth = DefineDepth(x, z);
                    PixelData pixelData = new PixelData(color, depth, x, z);

                    _pixelData.Add(pixelData);
                }
            }

            return _pixelData;
        }

        private Color FindClosestColorInPalette(Color originalColor, Palette palette)
        {
            int bestPaletteColorIndex = 0;
            float paletteColorMagnitude = float.MaxValue;

            for (int i = 0; i < palette.Colors.Count; i++)
            {
                float originalColorMagnitude = originalColor.SqrMagnitude(palette.Colors[i]);

                if (originalColorMagnitude < paletteColorMagnitude)
                {
                    paletteColorMagnitude = originalColorMagnitude;
                    bestPaletteColorIndex = i;
                }
            }

            return palette.Colors[bestPaletteColorIndex];
        }

        private Texture2D ResizeTexture()
        {
            Texture2D resizedTexture = new Texture2D(SquareLength, SquareLength);
            Texture2D pictureTexture = _levelConfigurationProvider.LevelConfiguration.Picture;

            for (int y = 0; y < SquareLength; y++)
            {
                for (int x = 0; x < SquareLength; x++)
                {
                    float u = (x + 0.5f) / SquareLength;
                    float v = (y + 0.5f) / SquareLength;

                    Color color = pictureTexture.GetPixelBilinear(u, v);

                    resizedTexture.SetPixel(x, y, color);
                }
            }

            resizedTexture.Apply();

            return resizedTexture;
        }

        private int DefineDepth(int x, int z)
        {
            int distanceFromCenterX = Mathf.Abs(x - 9);
            int distanceFromCenterZ = Mathf.Abs(z - 9);

            int distanceFromCenter = Mathf.Max(distanceFromCenterX, distanceFromCenterZ);

            if (distanceFromCenter >= 7)
                return 0;

            if (distanceFromCenter >= 3)
                return 1;

            return 2;
        }
    }
}