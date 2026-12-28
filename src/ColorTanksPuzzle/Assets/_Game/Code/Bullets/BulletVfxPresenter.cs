using System;
using _Game.Code.Service.Vfx;
using UnityEngine;
using VContainer;

namespace _Game.Code.Bullets
{
    public class BulletVfxPresenter : MonoBehaviour
    {
        [SerializeField] private Bullet _bullet;
        [SerializeField] private Vfx _trailVfxPrefab;
        [SerializeField] private Transform _trailSpawnPoint;
        
        private VfxService _vfxService;

        private Vfx _trailVfxInstance;

        [Inject]
        public void Construct(VfxService vfxService)
        {
            _vfxService = vfxService ?? throw new ArgumentNullException(nameof(vfxService));
        }

        private void OnEnable()
        {
            _bullet.FlyStarting += OnFlyingStarting;
            _bullet.FlyEnded += OnFlyingEnded;
        }

        private void OnDisable()
        {
            _bullet.FlyStarting -= OnFlyingStarting;
            _bullet.FlyEnded -= OnFlyingEnded;
        }

        private void OnFlyingStarting()
        {
            _trailVfxInstance = _vfxService.Play(_trailVfxPrefab, _trailSpawnPoint.position, _trailSpawnPoint.rotation, 
                _bullet.transform);
        }

        private void OnFlyingEnded()
        {
            _vfxService.Release(_trailVfxPrefab, _trailVfxInstance);
            _trailVfxInstance = null;
        }
    }
}