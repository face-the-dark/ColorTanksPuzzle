using System;
using System.Collections.Generic;
using _Game.Code.Bonuses;
using _Game.Code.Destroyers;
using _Game.Code.Generators.Data;
using _Game.Code.Generators.Pixels;
using _Game.Code.Generators.Tanks;
using _Game.Code.PersistenceProgress;
using _Game.Code.Players;
using _Game.Code.Spawners;
using _Game.Code.Utilities;
using VContainer;
using VContainer.Unity;

namespace _Game.Code.Infrastructure
{
    public class GameEntryPoint : IInitializable
    {
        private readonly GameRunner _gameRunner;

        private readonly DeterministicRandom _random;
        
        private readonly PixelDestroyer _pixelDestroyer;
        private readonly TankDestroyer _tankDestroyer;

        private readonly InputReader _inputReader;
        private readonly Selector _selector;
        private readonly TankDispatcher _tankDispatcher;
        private readonly IPlayerDataService _playerDataService;
        private readonly GameOver _gameOver;
        
        private readonly BonusBuyer _bonusBuyer;
        private readonly BonusActivator _bonusActivator;
        
        private readonly PixelDataGenerator _pixelDataGenerator;
        private readonly TanksDataGenerator _tanksDataGenerator;
        
        private readonly PixelArtSpawner _pixelArtSpawner;
        private readonly TankSpawner _tankSpawner;
        private readonly WaitingAreaCellSpawner _waitingAreaCellSpawner;

        [Inject]
        public GameEntryPoint(
            GameRunner gameRunner,
            DeterministicRandom random,
            PixelDestroyer pixelDestroyer,
            TankDestroyer tankDestroyer,
            InputReader inputReader,
            Selector selector,
            TankDispatcher tankDispatcher,
            IPlayerDataService playerDataService,
            GameOver gameOver,
            BonusBuyer bonusBuyer,
            BonusActivator bonusActivator,
            PixelDataGenerator pixelDataGenerator,
            TanksDataGenerator tanksDataGenerator, 
            PixelArtSpawner pixelArtSpawner, 
            TankSpawner tankSpawner, 
            WaitingAreaCellSpawner waitingAreaCellSpawner)
        {
            _gameRunner = gameRunner ?? throw new ArgumentNullException(nameof(gameRunner));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _pixelDestroyer = pixelDestroyer ?? throw new ArgumentNullException(nameof(pixelDestroyer));
            _tankDestroyer = tankDestroyer ?? throw new ArgumentNullException(nameof(tankDestroyer));
            _inputReader = inputReader ?? throw new ArgumentNullException(nameof(inputReader));
            _selector = selector ?? throw new ArgumentNullException(nameof(selector));
            _tankDispatcher = tankDispatcher ?? throw new ArgumentNullException(nameof(tankDispatcher));
            _playerDataService = playerDataService ?? throw new ArgumentNullException(nameof(playerDataService));
            _gameOver = gameOver ?? throw new ArgumentNullException(nameof(gameOver));
            _bonusBuyer = bonusBuyer ?? throw new ArgumentNullException(nameof(bonusBuyer));
            _pixelDataGenerator = pixelDataGenerator ?? throw new ArgumentNullException(nameof(pixelDataGenerator));
            _tanksDataGenerator = tanksDataGenerator ?? throw new ArgumentNullException(nameof(tanksDataGenerator));
            _pixelArtSpawner = pixelArtSpawner ?? throw new ArgumentNullException(nameof(pixelArtSpawner));
            _tankSpawner = tankSpawner ?? throw new ArgumentNullException(nameof(tankSpawner));
            _waitingAreaCellSpawner =
                waitingAreaCellSpawner ?? throw new ArgumentNullException(nameof(waitingAreaCellSpawner));
            _bonusActivator = bonusActivator ?? throw new ArgumentNullException(nameof(bonusActivator));
        }

        public void Initialize()
        {
            _gameRunner.Initialize();
            _random.Initialize();
            _pixelDestroyer.Initialize();
            _tankDestroyer.Initialize();
            _inputReader.Initialize();
            _selector.Initialize();
            _tankDispatcher.Initialize();
            _playerDataService.Initialize();
            _gameOver.Initialize();
            _bonusBuyer.Initialize();
            _bonusActivator.Initialize();

            List<PixelData> pixelsData = _pixelDataGenerator.Generate();
            List<TankData> tanksData = _tanksDataGenerator.Generate(pixelsData);

            _pixelArtSpawner.Spawn(pixelsData);
            _tankSpawner.Spawn(tanksData);
            _waitingAreaCellSpawner.SpawnStartCells();
        }
    }
}