using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proekt_1
{
    abstract class Creature
    {
        public string Name { get; set; }
        public int Health { get; protected set; }
        public int MaxHealth { get; protected set; }
        public int AttackPower { get; set; }

        public Creature(string name, int health, int attackPower)
        {
            Name = name;
            Health = MaxHealth = health;
            AttackPower = attackPower;
        }

        public virtual void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
            Console.WriteLine($"{Name} получает {damage} урона. Здоровье: {Health}/{MaxHealth}");
        }

        public bool IsAlive => Health > 0;
    }

}
