using System;
using UnityEngine;

namespace Domain.Models
{
    [Serializable]
    public class Cost
    {
        [SerializeField] private int _gold;

        public int Gold => _gold;

        public bool CanAfford(int currentGold) => currentGold >= Gold;
    }
}