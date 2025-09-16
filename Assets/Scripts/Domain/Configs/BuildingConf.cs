using System.Diagnostics;
using Domain.Models;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "BuildingConf", menuName = "Scriptable Objects/BuildingConf")]
public class BuildingConf : ScriptableObject
{
    public BuildingType BuildingType;
    public GameObject Prefab;
    
    public BuildingLevelConf[] Levels;
}
