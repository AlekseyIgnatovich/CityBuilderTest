using UnityEngine;
using Domain.Models;

namespace Infrastructure.Adapters
{
    public class PrefabFactory : MonoBehaviour
    {
        [SerializeField] private GameObject[] _buildingPrefabs;

        public GameObject Create(BuildingType type, Vector2 position)
        {
            var prefab = _buildingPrefabs[(int)type];
            return Instantiate(prefab, position, Quaternion.identity);
        }
    }
}