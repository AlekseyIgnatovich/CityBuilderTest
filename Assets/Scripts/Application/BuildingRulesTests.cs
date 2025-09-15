using System.Collections.Generic;
using Domain.Gameplay.Models;
using NUnit.Framework;
using Domain.Rules;
using Domain.Models;

public class BuildingRulesTests
{
    [Test]
    public void CanUpgrade_HouseLevel1_ReturnsTrue()
    {
        Assert.IsTrue(BuildingUpgradeRules.CanUpgrade(BuildingType.House, 1));
    }

    [Test]
    public void GetUpgradeCost_FarmLevel1_Returns40()
    {
        Assert.AreEqual(40, BuildingUpgradeRules.GetUpgradeCost(BuildingType.Farm, 0));
    }

    [Test]
    public void IsCellOccupied_WhenOccupied_ReturnsTrue()
    {
        var occupied = new HashSet<GridPosition> { new(5, 5) };
        Assert.IsTrue(GridRules.IsCellOccupied(new(5, 5), occupied));
    }
}