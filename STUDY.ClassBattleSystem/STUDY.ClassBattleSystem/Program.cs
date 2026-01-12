using STUDY.ClassBattleSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDY.ClassBattleSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Unit player = new Unit(100, 20, 12, "Player");
            Unit enemy = new Unit(75, 10, 7, "Enemy Mage");
            Random random = new Random();

            while (!player.IsDead && !enemy.IsDead)
            {
                Console.WriteLine($"{player.UnitName} HP: {player.HP}      {enemy.UnitName} HP: {enemy.HP}");

                // player turn
                Console.WriteLine("Player turn! What will you do?");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "a":
                        player.Attack(enemy);
                        break;
                    default:
                        player.Heal();
                        break;
                }
                if (player.IsDead || enemy.IsDead)
                    break;

                Console.WriteLine($"{player.UnitName} HP: {player.HP}      {enemy.UnitName} HP: {enemy.HP}");

                // Enemy turn
                Console.WriteLine("Enemy turn!");
                int rand = random.Next(0, 2);
                if (rand == 0)
                    enemy.Attack(player);
                else
                    enemy.Heal();
            }
        }
    }
}
