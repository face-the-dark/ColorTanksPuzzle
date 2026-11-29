using UnityEngine;

namespace _Game.Code.ColorRocketComponents
{
    public class RocketPoints : MonoBehaviour
    {
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Transform _targetPoint;
        
        public Vector3 SpawnPointPosition => _spawnPoint.position;
        public Vector3 TargetPosition => _targetPoint.position;
    }
}