using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace _Game.Code.Service.Vfx
{
    public class VfxService
    {
        private readonly IVfxFactory _vfxFactory;

        private readonly Dictionary<Vfx, ObjectPool<Vfx>> _pools = new();

        [Inject]
        public VfxService(IVfxFactory vfxFactory)
        {
            _vfxFactory = vfxFactory ?? throw new ArgumentNullException(nameof(vfxFactory));
        }

        public Vfx Play(Vfx vfx, Vector3 position, Quaternion rotation, Transform parent)
        {
            if (_pools.TryGetValue(vfx, out ObjectPool<Vfx> pool) == false)
            {
                pool = CreatePool(vfx);
                _pools.Add(vfx, pool);
            }

            Vfx poolVfx = pool.Get();
            poolVfx.Initialize(position, rotation, parent);
            
            return poolVfx;
        }

        public void Release(Vfx prefab, Vfx instance)
        {
            if (_pools.TryGetValue(prefab, out ObjectPool<Vfx> pool))
                pool.Release(instance);
        }

        private ObjectPool<Vfx> CreatePool(Vfx vfx)
        {
            return new ObjectPool<Vfx>(
                createFunc: () => _vfxFactory.Create(vfx),
                actionOnGet: v => v.Enable(),
                actionOnRelease: v => v.Disable(),
                actionOnDestroy: v => Object.Destroy(v.gameObject)
            );
        }
    }

    public interface IVfxFactory
    {
        Vfx Create(Vfx vfx);
    }

    public class VfxFactory : IVfxFactory
    {
        private readonly IObjectResolver _container;

        public VfxFactory(IObjectResolver container)
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        public Vfx Create(Vfx prefab)
        {
            return _container.Instantiate(prefab);
        }
    }
}