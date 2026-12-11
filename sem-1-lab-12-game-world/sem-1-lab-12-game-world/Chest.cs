using System;
using System.Collections.Generic;
using System.Text;

namespace sem_1_lab_12_game_world;

public class Chest : GameObject
{
    public Chest(int x, int y) : base(x, y) { }

    private bool _isOpen;
    public override char MapSymbol => _isOpen ? 'c' : 'C';

    public override string Interact(Player player)
    {
        if (!_isOpen)
        {
            _isOpen = true;
            return "Сундук открыт.";
        }
        return "Сундук уже открыт.";
    }

}
