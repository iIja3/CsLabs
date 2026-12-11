using System;
using System.Collections.Generic;
using System.Text;

namespace sem_1_lab_12_game_world;


public class Monster : GameObject
{
    public Monster(int x, int y) : base(x, y) { }
    public override char MapSymbol => 'M';
    public override string Interact(Player player)
    {
        player.TakeDamage(10);
        return $"Монстр нанёс 10 урона. Здоровье: {player.Health}";
    }
}
