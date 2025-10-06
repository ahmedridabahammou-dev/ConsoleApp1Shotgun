using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1Shotgun
{
    enum Action
    {
        Skjuta,
        Ladda,
        Blocka,
        Shotgun
    }

    class Player
    {
        public string Name { get; }
        public int Ammo { get; private set; }

        public Player(string name)
        {
            Name = name;
            Ammo = 0;
        }

        public void AddAmmo() => Ammo++;
        public void UseAmmo() { if (Ammo > 0) Ammo--; }
        public void Reset() => Ammo = 0;
    }
}
