using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Game.Code.Service.Vfx
{
    public class Vfx : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _particleSystem;
        [SerializeField] private List<ParticleSystem> _childParticleSystems;

        public event Action<Vfx> Completed;

        void OnParticleSystemStopped() =>
            Completed?.Invoke(this);

        public void Initialize(Vector3 position, Quaternion rotation, Transform parent)
        {
            transform.SetPositionAndRotation(position, rotation);
            transform.SetParent(parent);
        }

        public void Enable()
        {
            gameObject.SetActive(true);
            _particleSystem.Play();
        }

        public void Disable()
        {
            transform.SetParent(null);
            
            gameObject.SetActive(false);
        }

        public void SetColor(Color color)
        {
            ParticleSystem.MainModule particleSystemMain = _particleSystem.main;
            particleSystemMain.startColor = new ParticleSystem.MinMaxGradient(color);

            if (_childParticleSystems != null && _childParticleSystems.Count > 0)
            {
                foreach (ParticleSystem childParticleSystem in _childParticleSystems)
                {
                    ParticleSystem.MainModule childParticleSystemMain = childParticleSystem.main;
                    childParticleSystemMain.startColor = new ParticleSystem.MinMaxGradient(color);
                }
            }
        }
    }
}