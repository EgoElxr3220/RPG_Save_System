using System;
using System.Collections.Generic;
using System.Text;

namespace RPG_Save_System.Interfaces
{
    internal interface IGameCharacter
    {
        void TakeDamage(int amount);
        void LevelUp();
    }
}
