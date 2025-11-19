using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proekt_1
{
    internal class Knight : Creature
    {
        private int _potionCount = 2;

        public Knight(string name) : base(name, health: 100, attackPower: 15) { }

        public void Attack(Creature target)
        {
            Console.WriteLine($"{Name} атакует {target.Name}!");
            target.TakeDamage(AttackPower);
        }

        public void UsePotion()
        {
            if (_potionCount > 0 && Health < MaxHealth)
            {
                int heal = 25;
                Health = Math.Min(MaxHealth, Health + heal);
                _potionCount--;
                Console.WriteLine($"{Name} выпил зелье и восстановил {heal} HP! Здоровье: {Health}/{MaxHealth}");
            }
            else if (_potionCount == 0)
                Console.WriteLine($"{Name} больше нет зелий!");
            else
                Console.WriteLine($"{Name} здоров как бык — зелье не нужно.");
        }
    }
}
