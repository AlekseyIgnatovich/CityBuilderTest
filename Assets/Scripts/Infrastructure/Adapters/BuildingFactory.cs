using System.Linq;
using UnityEngine;
using Domain.Models;
using VContainer;

namespace Infrastructure.Adapters
{
    public class BuildingFactory : MonoBehaviour, IBuildingPrefabFactory
    {
        [SerializeField] private Transform _container;

        [Inject] private readonly GameConf _conf;

        public GameObject Create(BuildingType type, Vector3 position)
        {
            var prefab = _conf.buildings.FirstOrDefault(b=>b.BuildingType == type);
            if (prefab == null)
            {
                Debug.LogError($"BuildingFactory.Create: missing prefab ");
                return null;
            }

            return GameObject.Instantiate(prefab.Prefab, position, Quaternion.identity, _container);
        }
    }
    
    public interface IBuildingPrefabFactory
    {
        GameObject Create(BuildingType type, Vector3 position);
    }
}