using System;
using System.Collections.Generic;
using _Game.Code.Service.Vfx;
using UnityEngine;
using VContainer;

namespace _Game.Code.TankComponents
{
    public class TankVfxPresenter : MonoBehaviour
    {
        [SerializeField] private Tank _tank;
        [SerializeField] private Vfx _smokeVfxPrefab;
        [SerializeField] private List<Transform> _spawnPoints;
        [SerializeField] private Transform _parent;

        private readonly List<Vfx> _playingVfx = new();

        private VfxService _vfxService;

        [Inject]
        public void Construct(VfxService vfxService)
        {
            _vfxService = vfxService ?? throw new ArgumentNullException(nameof(vfxService));
        }

        private void OnEnable()
        {
            _tank.MovingStarting += OnMovingStarting;
            _tank.MovingStopped += OnMovingStopped;
        }

        private void OnDisable()
        {
            _tank.MovingStarting -= OnMovingStarting;
            _tank.MovingStopped -= OnMovingStopped;
        }

        private void OnMovingStarting()
        {
            foreach (Transform spawnPoint in _spawnPoints)
            {
                Vfx vfx = _vfxService.Play(_smokeVfxPrefab, spawnPoint.position, spawnPoint.rotation, _parent);
                _playingVfx.Add(vfx);
            }
        }

        private void OnMovingStopped(Tank tank)
        {
            foreach (Vfx vfx in _playingVfx)
            {
                _vfxService.Release(_smokeVfxPrefab, vfx);
            }

            _playingVfx.Clear();
        }
    }
}