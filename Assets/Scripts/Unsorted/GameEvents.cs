using System;
using Cysharp.Threading.Tasks;
using Domain.Gameplay.Models;
using Domain.Models;
using MessagePipe;
using UnityEngine;

namespace Application.Events
{
    public record BuildingPlacedEvent(BuildingData Data);
    public record BuildingRemovedEvent(GridPosition Position);
    public record BuildingUpgradedEvent(BuildingData Data);
    public record InsufficientGoldEvent(int Required, int Available);
    public record GoldUpdatedEvent(int NewAmount);
    public record SaveCompletedEvent;
    public record LoadCompletedEvent;
}