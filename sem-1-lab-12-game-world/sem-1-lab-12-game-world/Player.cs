using System;
using System.Collections.Generic;
using System.Text;

namespace sem_1_lab_12_game_world;

public class Player
{
    public const int MaxHealth = 30;
    public int Health { get; private set; } = MaxHealth;
    
    public void TakeDamage(int amount)
    {
        Health = Math.Max(0, Health - amount);
    }
    public void Heal( int amount)
    {
        Health = Math.Min(MaxHealth, Health + amount);
    }
}
