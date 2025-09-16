using Domain.Models;
using UnityEngine;

[CreateAssetMenu(fileName = "BuildingLevelConf", menuName = "Scriptable Objects/BuildingLevelConf")]
public class BuildingLevelConf : ScriptableObject
{
    public int Level;
    public Cost Cost;
    public int IncomeGold;
}
