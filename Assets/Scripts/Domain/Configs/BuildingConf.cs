using Domain.Models;
using UnityEngine;

[CreateAssetMenu(fileName = "BuildingConf", menuName = "Scriptable Objects/BuildingConf")]
public class BuildingConf : ScriptableObject
{
    public BuildingType buildingType;
    public GameObject prefab;
}
