using System;
using VContainer;
using VContainer.Unity;

namespace _Game.Code.Service.Vfx
{
    public class VfxFactory : IVfxFactory
    {
        private readonly IObjectResolver _container;

        [Inject]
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