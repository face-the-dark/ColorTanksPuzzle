using System;
using _Game.Code.Utilities;
using DG.Tweening;
using UnityEngine;
using VContainer;

namespace _Game.Code.ColorRocketComponents
{
    public class ColorRocket : MonoBehaviour
    {
        private static readonly Quaternion NoseAlongYAxisCorrection = Quaternion.Euler(90f, 0f, 0f);

        [SerializeField] private Renderer _renderer;
        [SerializeField] private Transform _rocketModel;

        [SerializeField] private float _arcControlPointHeight = 25f;
        [SerializeField] private float _flightDurationSeconds = 2f;
        [SerializeField] private Ease _flightEase = Ease.InQuad;

        [SerializeField] private float _secondsPerFullRoll = 1.2f;

        private Vector3 _targetPosition;

        private Tween _flightTween;
        private Tween _rollTween;

        private Color _color;
        private RocketPoints _rocketPoints;

        public event Action<ColorRocket> RocketArrived;

        public Color Color => _color;

        [Inject]
        public void Construct(RocketPoints rocketPoints)
        {
            _rocketPoints = rocketPoints ?? throw new ArgumentNullException(nameof(rocketPoints));
        }

        public void Initialize(Color pixelColor)
        {
            _color = pixelColor;

            _renderer.sharedMaterial = new Material(_renderer.sharedMaterial)
            {
                color = _color
            };

            transform.position = _rocketPoints.SpawnPointPosition;
            _targetPosition = _rocketPoints.TargetPosition;

            Launch();
        }

        private void Launch()
        {
            KillTweens();

            Vector3 startPosition = transform.position;

            BezierPath flightPath = BuildFlightPath(startPosition, _targetPosition);
            Vector3 backSideDirection = GetHorizontalDirectionAwayFromTarget(startPosition, _targetPosition);

            transform.rotation = GetRocketRotation(Vector3.up, backSideDirection);

            StartFlight(flightPath, backSideDirection);
            StartRoll();
        }

        private BezierPath BuildFlightPath(Vector3 startPosition, Vector3 targetPosition)
        {
            Vector3 pointAboveStart = startPosition + Vector3.up * _arcControlPointHeight;
            Vector3 pointAboveTarget = targetPosition + Vector3.up * _arcControlPointHeight;

            return new BezierPath(startPosition, pointAboveStart, pointAboveTarget, targetPosition);
        }

        private void StartFlight(BezierPath flightPath, Vector3 backSideDirection)
        {
            _flightTween = DOVirtual
                .Float(0f, 1f, _flightDurationSeconds,
                    flightProgress => MoveAndRotateRocket(flightPath, flightProgress, backSideDirection))
                .SetEase(_flightEase)
                .OnComplete(OnRocketArrived);
        }

        private void MoveAndRotateRocket(BezierPath flightPath, float flightProgress, Vector3 backSideDirection)
        {
            transform.position = flightPath.GetPosition(flightProgress);

            Vector3 flightDirection = flightPath.GetDirection(flightProgress);
            transform.rotation = GetRocketRotation(flightDirection, backSideDirection);
        }

        private Quaternion GetRocketRotation(Vector3 flightDirection, Vector3 backSideDirection)
        {
            return Quaternion.LookRotation(flightDirection, backSideDirection) * NoseAlongYAxisCorrection;
        }

        private Vector3 GetHorizontalDirectionAwayFromTarget(Vector3 startPosition, Vector3 targetPosition)
        {
            Vector3 horizontalDirectionToTarget =
                Vector3.ProjectOnPlane(targetPosition - startPosition, Vector3.up);

            bool targetIsDirectlyAboveOrBelow = horizontalDirectionToTarget.sqrMagnitude < 0.0001f;
            if (targetIsDirectlyAboveOrBelow)
                return -Vector3.forward;

            return -horizontalDirectionToTarget.normalized;
        }

        private void StartRoll()
        {
            if (_rocketModel == null || _secondsPerFullRoll <= 0f)
                return;

            _rocketModel.localRotation = Quaternion.identity;

            Vector3 fullTurnAroundYAxis = new Vector3(0f, 360f, 0f);

            _rollTween = _rocketModel
                .DOLocalRotate(fullTurnAroundYAxis, _secondsPerFullRoll, RotateMode.LocalAxisAdd)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Restart);
        }

        private void KillTweens()
        {
            _flightTween?.Kill();
            _rollTween?.Kill();
        }

        private void OnRocketArrived()
        {
            RocketArrived?.Invoke(this);
        }

        private void OnDestroy() => KillTweens();
    }
}