using System;
using System.Collections.Generic;
using _Game.Code.Generators.Data;
using _Game.Code.Spawners.Lines;
using VContainer;

namespace _Game.Code.Generators.Tanks
{
    public class TankLaneDistributor
    {
        private readonly int _linesCount;

        [Inject]
        public TankLaneDistributor(SpawnLines spawnLines)
        {
            if (spawnLines.LinesCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(spawnLines.LinesCount));

            _linesCount = spawnLines.LinesCount;
        }

        public void Distribute(List<TankData> tanks)
        {
            if (tanks == null || tanks.Count == 0)
                throw new ArgumentNullException(nameof(tanks));

            for (int i = 0; i < tanks.Count; i++)
            {
                int lineIndex = i % _linesCount;
                tanks[i].LineIndex = lineIndex;
            }
        }
    }
}