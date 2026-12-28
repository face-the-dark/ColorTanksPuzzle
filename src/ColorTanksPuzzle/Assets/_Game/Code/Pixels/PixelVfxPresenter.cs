using System;
using _Game.Code.Service.Vfx;
using UnityEngine;
using VContainer;

namespace _Game.Code.Pixels
{
    public class PixelVfxPresenter : MonoBehaviour
    {
        [SerializeField] private Pixel _pixel;
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Vfx _smokeVfxPrefab;
        
        private VfxService _vfxService;

        [Inject]
        public void Construct(VfxService vfxService)
        {
            _vfxService = vfxService ?? throw new ArgumentNullException(nameof(vfxService));
        }

        private void OnEnable()
        {
            _pixel.Died += OnDied;
        }

        private void OnDisable()
        {
            _pixel.Died -= OnDied;
        }

        private void OnDied()
        {
            Vfx vfx = _vfxService.Play(_smokeVfxPrefab,  _spawnPoint.position,  _spawnPoint.rotation, null);
            vfx.Completed += OnVfxCompleted;
            vfx.SetColor(_pixel.Color);
        }

        private void OnVfxCompleted(Vfx vfx)
        {
            vfx.Completed -= OnVfxCompleted;
            _vfxService.Release(_smokeVfxPrefab, vfx);
        }
    }
}