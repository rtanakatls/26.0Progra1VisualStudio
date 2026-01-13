using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    internal class Menu
    {
        private Enemy enemy;
        private Player player;

        public void Execute()
        {
            Gameplay();
        }

        private void Gameplay()
        {
            enemy = new Enemy("Pepito", 100);
            CreatePlayer();

            while(enemy.IsAlive() && player.IsAlive())
            {
                PlayerTurn();
                if(enemy.IsAlive())
                {
                    EnemyTurn();
                }
            }
        }

        private void EnemyTurn()
        {
            Console.WriteLine("La dificultad es muy fácil por lo que el enemigo no hace nada");
        }

        private void PlayerTurn()
        {
            Console.WriteLine($"Turno de {player.Name}. Tiene {player.Life} de vida y {player.Damage} de daño");
            Console.WriteLine("Introduce el número de la acción:");
            Console.WriteLine("1. Atacar");
            Console.WriteLine("2. Pasar el turno");

            string input = Console.ReadLine();

            switch(input)
            {
                case "1":
                    enemy.TakeDamage(player.Damage);
                    Console.WriteLine($"{player.Name} ataca a {enemy.Name}");
                    Console.WriteLine($"{enemy.Name} pierde {player.Damage}");
                    if (!enemy.IsAlive())
                    {
                        Console.WriteLine($"{enemy.Name} muere");
                    }
                    break;
            }

        }

        private void CreatePlayer()
        {
            string name;
            int life;
            int damage;

            Console.WriteLine("Introduce tu nombre:");
            name = Console.ReadLine();
            Console.WriteLine("Introduce tu vida:");
            life = int.Parse(Console.ReadLine());
            Console.WriteLine("Introduce tu daño:");
            damage = int.Parse(Console.ReadLine());

            player = new Player(name, life, damage);
        }


    }
}
