using System;
using System.Collections.Generic;
using _Game.Code.Generators.Data;
using _Game.Code.Infrastructure;
using _Game.Code.Pixels;
using UnityEngine;
using VContainer;

namespace _Game.Code.Spawners
{
    public class PixelArtSpawner
    {
        private const int SquareLength = 20;

        private const int Offset = 1;
        private const float Divisor = 2f;
        
        private readonly Transform _container;
        private readonly IGameFactory _gameFactory;
        
        private readonly List<Pixel> _pixels = new();

        [Inject]
        public PixelArtSpawner(Transform pixelArtContainer, IGameFactory gameFactory)
        {
            _container = pixelArtContainer ?? throw new ArgumentNullException(nameof(pixelArtContainer));
            _gameFactory = gameFactory ?? throw new ArgumentNullException(nameof(gameFactory));
        }

        public event Action<List<Pixel>> PixelsSpawned;

        public void Spawn(List<PixelData> pixelsData)
        {
            float xOffset = (SquareLength - Offset) / Divisor - _container.position.x;
            float zOffset = (SquareLength - Offset) / Divisor - _container.position.z;

            foreach (PixelData pixelData in pixelsData)
            {
                float positionX = pixelData.PositionX - xOffset;
                float positionZ = pixelData.PositionZ - zOffset;
                Vector3 position = new Vector3(positionX, _container.transform.position.y, positionZ);

                Pixel pixel = _gameFactory.CreatePixel(position, _container.transform);
                pixel.Initialize(pixelData.Color);

                _pixels.Add(pixel);
            }

            PixelsSpawned?.Invoke(_pixels);
        }
    }
}