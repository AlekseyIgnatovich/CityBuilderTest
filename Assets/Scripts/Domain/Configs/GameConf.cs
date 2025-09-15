using UnityEngine;

[CreateAssetMenu(fileName = "GameConf", menuName = "Scriptable Objects/GameConf")]
public class GameConf : ScriptableObject
{
    public BuildingConf[] buildings;
}
