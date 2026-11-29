using System.Collections;
using _Game.Code.Extensions;
using UnityEngine;
using VContainer;

namespace _Game.Code.Coins
{
    public class Coin : MonoBehaviour
    {
        [SerializeField] private float _duration = 0.8f;
        [SerializeField] private float _arcHeight = 1.5f;

        private Camera _camera;

        private Coroutine _flyCoroutine;

        [Inject]
        public void Construct(Camera mainCamera) => 
            _camera = mainCamera;

        public void StartFly(RectTransform coinUITarget)
        {
            this.StopCurrentCoroutine(ref _flyCoroutine);
            _flyCoroutine = StartCoroutine(Fly(coinUITarget));
        }

        private IEnumerator Fly(RectTransform coinUITarget)
        {
            transform.rotation = _camera.transform.rotation;

            Vector3 startPosition = transform.position;
            Vector3 middlePosition = startPosition + Vector3.up * _arcHeight;

            float distance = Vector3.Dot(startPosition - _camera.transform.position, _camera.transform.forward);

            float time = 0f;

            while (time < _duration)
            {
                time += Time.deltaTime;
                float step = time / _duration;

                Vector3 screenTarget = RectTransformUtility.WorldToScreenPoint(null, coinUITarget.position);
                Vector3 target = _camera.ScreenToWorldPoint(new Vector3(screenTarget.x, screenTarget.y, distance));

                transform.position = Mathf.Pow(1 - step, 2) * startPosition +
                                     2 * (1 - step) * step * middlePosition +
                                     Mathf.Pow(step, 2) * target;
                
                transform.rotation = _camera.transform.rotation * Quaternion.Euler(0f, time * 360f, 0f);

                yield return null;
            }

            Destroy(gameObject);
        }
    }
}