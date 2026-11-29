

using UnityEngine;

namespace _Game.Code.Utilities
{
    public struct BezierPath
    {
        public readonly Vector3 StartPoint;
        public readonly Vector3 EndPoint;
        
        private readonly Vector3 _controlPointNearStart;
        private readonly Vector3 _controlPointNearEnd;
 
        public BezierPath(
            Vector3 startPoint, 
            Vector3 controlPointNearStart,
            Vector3 controlPointNearEnd, 
            Vector3 endPoint)
        {
            StartPoint = startPoint;
            _controlPointNearStart = controlPointNearStart;
            _controlPointNearEnd = controlPointNearEnd;
            EndPoint = endPoint;
        }
 
        public Vector3 GetPosition(float progress)
        {
            float remaining = 1f - progress;
 
            return remaining * remaining * remaining * StartPoint
                   + 3f * remaining * remaining * progress * _controlPointNearStart
                   + 3f * remaining * progress * progress * _controlPointNearEnd
                   + progress * progress * progress * EndPoint;
        }
 
        public Vector3 GetDirection(float progress)
        {
            float remaining = 1f - progress;
 
            Vector3 tangent =
                3f * remaining * remaining * (_controlPointNearStart - StartPoint)
                + 6f * remaining * progress * (_controlPointNearEnd - _controlPointNearStart)
                + 3f * progress * progress * (EndPoint - _controlPointNearEnd);
 
            return tangent.normalized;
        }
    }
}