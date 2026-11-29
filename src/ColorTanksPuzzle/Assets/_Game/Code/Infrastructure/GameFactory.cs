using System;
using _Game.Code.Bullets;
using _Game.Code.Coins;
using _Game.Code.ColorRocketComponents;
using _Game.Code.Infrastructure.Assets;
using _Game.Code.Pixels;
using _Game.Code.TankComponents;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace _Game.Code.Infrastructure
{
    public class GameFactory : IGameFactory
    {
        private readonly IObjectResolver _container;
        private readonly IAssetLoadService _assetLoadService;

        [Inject]
        public GameFactory(IObjectResolver container, IAssetLoadService assetLoadService)
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _assetLoadService = assetLoadService ?? throw new ArgumentNullException(nameof(assetLoadService));
        }

        public Bullet CreateBullet(Vector3 position)
        {
            Bullet bulletPrefab = _assetLoadService.LoadBulletPrefab();

            return _container.Instantiate(bulletPrefab, position, Quaternion.identity);
        }

        public Tank CreateTank(Transform parent)
        {
            Tank tankPrefab = _assetLoadService.LoadTankPrefab();

            return _container.Instantiate(tankPrefab, parent);
        }

        public ColorRocket CreateColorRocket()
        {
            ColorRocket colorRocketPrefab = _assetLoadService.LoadColorRocketPrefab();

            return _container.Instantiate(colorRocketPrefab);
        }

        public Coin CreateCoin(Vector3 position)
        {
            Coin coinPrefab = _assetLoadService.LoadCoinPrefab();

            return _container.Instantiate(coinPrefab, position, Quaternion.identity);
        }

        public Pixel CreatePixel(Vector3 position, Transform parent)
        {
            Pixel pixelPrefab = _assetLoadService.LoadPixelPrefab();

            return _container.Instantiate(pixelPrefab, position, Quaternion.identity, parent);
        }
    }
}