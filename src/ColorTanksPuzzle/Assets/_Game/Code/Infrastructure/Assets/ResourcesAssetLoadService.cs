using System.Collections.Generic;
using System.Linq;
using _Game.Code.Bullets;
using _Game.Code.Coins;
using _Game.Code.ColorRockets;
using _Game.Code.Configurations;
using _Game.Code.Configurations.Bonuses;
using _Game.Code.Configurations.Difficulty;
using _Game.Code.Configurations.Palettes;
using _Game.Code.Pixels;
using _Game.Code.Service;
using _Game.Code.Service.Vfx;
using _Game.Code.TankComponents;
using _Game.Code.WaitingAreas;
using UnityEngine;

namespace _Game.Code.Infrastructure.Assets
{
    public class ResourcesAssetLoadService : IAssetLoadService
    {
        public List<DifficultyConfiguration> LoadDifficultyConfigurations() =>
            Resources
                .LoadAll<DifficultyConfiguration>(AssetPath.DifficultyConfigurationPath)
                .ToList();

        public Palette LoadPalette() => 
            Resources.Load<Palette>(AssetPath.PalettePath);

        public Pixel LoadPixelPrefab() => 
            Resources.Load<Pixel>(AssetPath.PixelPrefabPath);

        public Tank LoadTankPrefab() => 
            Resources.Load<Tank>(AssetPath.TankPrefabPath);

        public Bullet LoadBulletPrefab() => 
            Resources.Load<Bullet>(AssetPath.BulletPrefabPath);

        public WaitingAreaCell LoadWaitingAreaCellPrefab() => 
            Resources.Load<WaitingAreaCell>(AssetPath.WaitingAreaCellPrefabPath);

        public BonusesConfiguration LoadBonusesConfiguration() => 
            Resources.Load<BonusesConfiguration>(AssetPath.BonusesConfigurationPath);

        public TankConfiguration LoadTankConfiguration() => 
            Resources.Load<TankConfiguration>(AssetPath.TankConfigurationPath);

        public ColorRocket LoadColorRocketPrefab() => 
            Resources.Load<ColorRocket>(AssetPath.ColorRocketPrefabPath);

        public Coin LoadCoinPrefab() => 
            Resources.Load<Coin>(AssetPath.CoinPrefabPath);

        public Vfx LoadVfxPrefab(string path) => 
            Resources.Load<Vfx>(path);
    }
}