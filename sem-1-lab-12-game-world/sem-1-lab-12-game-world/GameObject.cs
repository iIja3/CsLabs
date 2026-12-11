using System;
using System.Collections.Generic;
using System.Text;

namespace sem_1_lab_12_game_world;

public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }
    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }
    public abstract char MapSymbol { get; }
    public abstract string Interact(Player player);
}
