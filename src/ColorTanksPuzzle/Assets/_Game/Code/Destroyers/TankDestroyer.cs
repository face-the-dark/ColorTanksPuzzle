using System;
using System.Collections.Generic;
using _Game.Code.Spawners;
using _Game.Code.TankComponents;
using UnityEngine;
using VContainer;

namespace _Game.Code.Destroyers
{
    public class TankDestroyer : IDisposable
    {
        private readonly TankSpawner _tankSpawner;
        
        private List<Tank> _tanks;

        [Inject]
        public TankDestroyer(TankSpawner tankSpawner)
        {
            _tankSpawner = tankSpawner ?? throw new ArgumentNullException(nameof(tankSpawner));
        }

        public void Initialize()
        {
            _tankSpawner.TanksSpawned += OnTankSpawned;
        }

        public void Dispose()
        {
            _tankSpawner.TanksSpawned -= OnTankSpawned;
        }

        public void Destroy(Tank tank)
        {
            tank.Died -= Destroy;
            
            _tanks.Remove(tank);
            
            tank.Unblock();
            tank.Die();
        }
        
        public void DestroyAllByColor(Color color)
        {
            _tanks
                .FindAll(x => x.Color == color && x.IsMoving == false)
                .ForEach(Destroy);
        }
        
        private void OnTankSpawned(List<Tank> tanks)
        {
            _tanks = tanks;

            foreach (Tank tank in tanks) 
                tank.Died += Destroy;
        }
    }
}