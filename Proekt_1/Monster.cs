using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proekt_1
{
    internal class Monster : Creature
    {
        public Monster(string name) : base(name, health: 60, attackPower: 12) { }

        public void Attack(Creature target)
        {
            Console.WriteLine($"{Name} рычит и атакует {target.Name}!");
            target.TakeDamage(AttackPower);
        }
    }
}
