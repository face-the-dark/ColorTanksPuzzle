using System;
using System.Collections.Generic;
using System.Linq;
using _Game.Code.Generators.Data;
using _Game.Code.Infrastructure;
using _Game.Code.Spawners.Lines;
using _Game.Code.TankComponents;
using VContainer;

namespace _Game.Code.Spawners
{
    public class TankSpawner
    {
        private readonly SpawnLines _spawnLines;
        private readonly IGameFactory _gameFactory;
        
        private readonly List<Tank> _spawnedTanks = new();

        [Inject]
        public TankSpawner(SpawnLines spawnLines, IGameFactory gameFactory)
        {
            _spawnLines = spawnLines ?? throw new ArgumentNullException(nameof(spawnLines));
            _gameFactory = gameFactory ?? throw new ArgumentNullException(nameof(gameFactory));
        }

        public event Action<List<Tank>> TanksSpawned;

        public void Spawn(List<TankData> tanksData)
        {
            IReadOnlyList<SpawnLine> spawnLines = _spawnLines.Lines;

            for (int i = 0; i < spawnLines.Count; i++)
            {
                int laneIndex = i;
                IEnumerable<TankData> tanksDataByLineIndex = tanksData.Where(x => x.LineIndex == laneIndex);

                foreach (TankData tankData in tanksDataByLineIndex)
                {
                    SpawnLine spawnLine = spawnLines[i];

                    Spawn(tankData, spawnLine);
                }
            }

            TanksSpawned?.Invoke(_spawnedTanks);

            foreach (SpawnLine spawnLine in spawnLines)
                spawnLine.UnblockFirstTank();
        }

        private void Spawn(TankData tankData, SpawnLine spawnLine)
        {
            Tank tank = _gameFactory.CreateTank(spawnLine.transform);
            tank.Initialize(tankData);

            spawnLine.Add(tank);
            _spawnedTanks.Add(tank);
        }
    }
}