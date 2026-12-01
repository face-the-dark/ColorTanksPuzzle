using UnityEngine;

namespace _Game.Code.Service.Vfx
{
    public class Vfx : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _particleSystem;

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
            _particleSystem.Stop();
            gameObject.SetActive(false);
        }
    }
}