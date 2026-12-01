using UnityEngine;

namespace _Game.Code.ColorRockets
{
    public readonly struct BezierPath
    {
        private readonly Vector3 _startPoint;
        private readonly Vector3 _endPoint;
        private readonly Vector3 _controlPointNearStart;
        private readonly Vector3 _controlPointNearEnd;

        public BezierPath(
            Vector3 startPoint,
            Vector3 controlPointNearStart,
            Vector3 controlPointNearEnd,
            Vector3 endPoint)
        {
            _startPoint = startPoint;
            _controlPointNearStart = controlPointNearStart;
            _controlPointNearEnd = controlPointNearEnd;
            _endPoint = endPoint;
        }

        public Vector3 GetPosition(float progress)
        {
            float remaining = 1f - progress;

            return remaining * remaining * remaining * _startPoint +
                   3f * remaining * remaining * progress * _controlPointNearStart +
                   3f * remaining * progress * progress * _controlPointNearEnd +
                   progress * progress * progress * _endPoint;
        }

        public Vector3 GetDirection(float progress)
        {
            float remaining = 1f - progress;

            Vector3 tangent = 3f * remaining * remaining * (_controlPointNearStart - _startPoint) +
                              6f * remaining * progress * (_controlPointNearEnd - _controlPointNearStart) +
                              3f * progress * progress * (_endPoint - _controlPointNearEnd);

            return tangent.normalized;
        }
    }
}