using System;
using System.Collections.Generic;
using System.Text;

namespace sem_1_lab_12_game_world;

public class Campfire : GameObject
{
    public Campfire(int x, int y) : base(x, y) { }

    public override char MapSymbol => 'F';
    public override string Interact(Player player)
    {
        player.Heal(5);
        return $"Костёр восстановил 5 здоровья. Здоровье: {player.Health}";
    }
}
