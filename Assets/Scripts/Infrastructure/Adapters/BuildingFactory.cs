using System.Linq;
using UnityEngine;
using Domain.Gameplay.Models;
using Domain.Models;
using VContainer;

namespace Infrastructure.Adapters
{
    
    public class BuildingFactory : MonoBehaviour, IBuildingPrefabFactory
    {
        [SerializeField] private GameObject _housePrefab;
        [SerializeField] private GameObject _farmPrefab;
        [SerializeField] private GameObject _minePrefab;
        [SerializeField] private Transform _container;

        [Inject] private readonly GameConf _conf;
        

        public GameObject Create(BuildingType type, Vector3 position)
        {
            var prefab = _conf.buildings.FirstOrDefault(b=>b.buildingType == type);
            if (prefab == null)
            {
                Debug.LogError($"Префаб для {type} не назначен!");
                return null;
            }

            return GameObject.Instantiate(prefab.prefab, position, Quaternion.identity, _container);
        }
    }
    
    public interface IBuildingPrefabFactory
    {
        GameObject Create(BuildingType type, Vector3 position);
    }
}