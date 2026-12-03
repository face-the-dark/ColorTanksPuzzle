using System;
using _Game.Code.Service.Vfx;
using UnityEngine;
using VContainer;

namespace _Game.Code.ColorRockets
{
    public class RocketVfxPresenter : MonoBehaviour
    {
        [SerializeField] private ColorRocket _colorRocket;
        [SerializeField] private Vfx _explosionVfxPrefab;

        private VfxService _vfxService;

        [Inject]
        public void Construct(VfxService vfxService)
        {
            _vfxService = vfxService ?? throw new ArgumentNullException(nameof(vfxService));
        }

        private void OnEnable()
        {
            _colorRocket.Arrived += OnArrived;
        }

        private void OnDisable()
        {
            _colorRocket.Arrived -= OnArrived;
        }

        private void OnArrived(ColorRocket rocket)
        {
            Vfx vfx = _vfxService.Play(_explosionVfxPrefab, rocket.transform.position, Quaternion.identity, null);
            vfx.Completed += OnVfxCompleted;
        }

        private void OnVfxCompleted(Vfx vfx)
        {
            vfx.Completed -= OnVfxCompleted;
            _vfxService.Release(_explosionVfxPrefab, vfx);
        }
    }
}