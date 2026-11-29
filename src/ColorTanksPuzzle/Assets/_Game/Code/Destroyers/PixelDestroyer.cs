using System;
using System.Collections.Generic;
using _Game.Code.Coins;
using _Game.Code.Pixels;
using _Game.Code.Spawners;
using UnityEngine;
using VContainer;

namespace _Game.Code.Destroyers
{
    public class PixelDestroyer : IDisposable
    {
        private readonly PixelArtSpawner _pixelArtSpawner;
        private readonly CoinsCounter _coinsCounter;

        private List<Pixel> _pixels;

        public event Action AllPixelsDestroyed;

        [Inject]
        public PixelDestroyer(PixelArtSpawner pixelArtSpawner, CoinsCounter coinsCounter)
        {
            _pixelArtSpawner = pixelArtSpawner ?? throw new ArgumentNullException(nameof(pixelArtSpawner));
            _coinsCounter = coinsCounter ?? throw new ArgumentNullException(nameof(coinsCounter));
        }

        public void Initialize()
        {
            _pixelArtSpawner.PixelsSpawned += OnPixelsSpawned;
        }

        public void Dispose()
        {
            _pixelArtSpawner.PixelsSpawned -= OnPixelsSpawned;
        }

        public void Destroy(Pixel pixel)
        {
            _pixels.Remove(pixel);

            pixel.Die();

            _coinsCounter.IncreaseMoney();

            if (_pixels.Count == 0)
                AllPixelsDestroyed?.Invoke();
        }

        public void DestroyAllByColor(Color color) =>
            _pixels.FindAll(x => x.Color == color).ForEach(Destroy);

        public bool TryGetPixelsByColor(Color color, out List<Pixel> pixels)
        {
            pixels = _pixels.FindAll(pixel => pixel.Color == color);

            return pixels.Count > 0;
        }

        private void OnPixelsSpawned(List<Pixel> pixels)
        {
            if (pixels == null || pixels.Count <= 0)
                throw new ArgumentNullException(nameof(pixels));
            
            _pixels = pixels;
        }
    }
}