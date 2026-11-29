using System;
using System.Collections.Generic;
using System.Linq;
using _Game.Code.Generators.Data;
using UnityEngine;
using VContainer;

namespace _Game.Code.Generators.Tanks
{
    public class TanksDataGenerator
    {
        private readonly TankHpGenerator _hpGenerator;
        private readonly TankOrderGenerator _orderGenerator;
        private readonly TankLaneDistributor _laneDistributor;

        [Inject]
        public TanksDataGenerator(
            TankHpGenerator hpGenerator,
            TankOrderGenerator orderGenerator,
            TankLaneDistributor laneDistributor)
        {
            _hpGenerator = hpGenerator ?? throw new ArgumentNullException(nameof(hpGenerator));
            _orderGenerator = orderGenerator ?? throw new ArgumentNullException(nameof(orderGenerator));
            _laneDistributor = laneDistributor ?? throw new ArgumentNullException(nameof(laneDistributor));
        }

        public List<TankData> Generate(List<PixelData> pixelsData)
        {
            List<TankData> tanksData = new();

            List<KeyValuePair<Color, List<PixelData>>> orderedPixelsDataByColor = OrderPixelsDataByColor(pixelsData);

            foreach (KeyValuePair<Color, List<PixelData>> pixelsDataByColor in orderedPixelsDataByColor)
            {
                Color color = pixelsDataByColor.Key;
                List<PixelData> dataByColor = pixelsDataByColor.Value;

                List<PixelData> orderedPixelsDataByDepth = OrderPixelsDataByDepth(dataByColor);

                GenerateTanksDataForColor(color, orderedPixelsDataByDepth, tanksData);
            }

            tanksData = _orderGenerator.OrderByDepth(tanksData);

            _laneDistributor.Distribute(tanksData);

            return tanksData;
        }

        private List<KeyValuePair<Color, List<PixelData>>> OrderPixelsDataByColor(List<PixelData> pixelsData)
        {
            return pixelsData
                .GroupBy(p => p.Color)
                .OrderBy(g => g.Key.GetHashCode())
                .Select(g => new KeyValuePair<Color, List<PixelData>>(g.Key, g.ToList()))
                .ToList();
        }

        private List<PixelData> OrderPixelsDataByDepth(List<PixelData> pixelsData)
        {
            return pixelsData
                .OrderBy(pixel => pixel.Depth)
                .ToList();
        }

        private void GenerateTanksDataForColor(Color color, List<PixelData> pixelData, List<TankData> tanksData)
        {
            List<int> hpValues = _hpGenerator.GenerateTanksHpByPixelsCount(pixelData.Count);

            int pixelIndex = 0;

            foreach (int hp in hpValues)
            {
                PixelData firstPixel = pixelData[pixelIndex];

                TankData tank = new TankData(color, hp, firstPixel.Depth);

                tanksData.Add(tank);

                pixelIndex += hp;
            }
        }
    }
}