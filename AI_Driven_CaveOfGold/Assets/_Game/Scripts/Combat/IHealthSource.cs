using System;

namespace CaveOfGold.Combat
{
    public interface IHealthSource
    {
        int CurrentHealth { get; }
        int MaxHealth { get; }
        event Action<int> HealthChanged;
        event Action HealthReset;
    }
}
