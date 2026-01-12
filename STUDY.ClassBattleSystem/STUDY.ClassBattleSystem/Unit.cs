using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDY.ClassBattleSystem
{
    internal class Unit
    {
        // Field declarations
        private int currentHp;
        private int maxHp;
        private int attackPower;
        private int healPower;
        private string unitName;
        private Random random;

        public int HP { get { return currentHp; } }
        public string UnitName { get { return unitName; } }
        public bool IsDead { get { return currentHp <= 0; } }
        // Constructor
        public Unit(int maxHp, int attackPower, int healPower, string unitName)
        {
            this.maxHp = maxHp;
            this.currentHp = maxHp;
            this.attackPower = attackPower;
            this.healPower = healPower;
            this.unitName = unitName;
            this.random = new Random();
        }

        // Attack Method
        public void Attack(Unit unitToAttack)
        {
            double rng = random.NextDouble();
            rng = rng / 2 + 0.75f;
            int randDamge = (int)(attackPower * rng);
            unitToAttack.TakeDamage(randDamge);
            Console.WriteLine($"{unitName} attacks {unitToAttack.unitName} and deals {randDamge} damage.");
        }

        // Take damage method
        public void TakeDamage(int damage)
        {
            currentHp -= damage;

            if (IsDead)
                Console.WriteLine($"{unitName} has been defeated!");
        }

        // Healing method
        public void Heal()
        {
            double rng = random.NextDouble();
            rng = rng / 2 + 0.75f;
            int heal = (int)(rng * healPower);
            currentHp = heal + currentHp > maxHp ? maxHp : currentHp + heal;
            Console.WriteLine($"{unitName} heals {heal}");
        }
    }
}
