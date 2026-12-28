using System;
using _Game.Code.Bullets;
using _Game.Code.Spawners;
using UnityEngine;
using VContainer;

namespace _Game.Code.Pixels
{
    [RequireComponent(typeof(PixelAnimator))]
    public class Pixel : MonoBehaviour
    {
        [SerializeField] private Renderer _renderer;

        private PixelAnimator _animator;
        private CoinSpawner _coinSpawner;

        private Color _color;
        private Bullet _destructionBullet;

        public event Action Died;
        
        public Color Color => _color;
        public Bullet DestructionBullet => _destructionBullet;

        [Inject]
        public void Construct(CoinSpawner coinSpawner)
        {
            _coinSpawner = coinSpawner ?? throw new ArgumentNullException(nameof(coinSpawner));
        }

        public void Initialize(Color color)
        {
            _color = color;
            
            ApplyColor(color);
        }

        private void Awake()
        {
            _animator = GetComponent<PixelAnimator>();
        }

        public void MarkForDestruction(Bullet bullet)
        {
            _destructionBullet = bullet ?? throw new InvalidOperationException(nameof(bullet));
        }

        public void Die()
        {
            Died?.Invoke();
            
            _coinSpawner.Spawn(transform.position);

            _animator.Die();
        }
        
        private void ApplyColor(Color color)
        {
            Material newMaterial = new Material(_renderer.sharedMaterial)
            {
                color = color
            };

            _renderer.sharedMaterial = newMaterial;
        }
    }
}