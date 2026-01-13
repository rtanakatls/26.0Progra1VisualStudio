using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    internal class Menu
    {
        private List<Enemy> enemies;
        private Player player;

        public void Execute()
        {
            CreateEnemies();
            CreatePlayer();
            Gameplay();
        }

        private void CreateEnemies()
        {
            enemies = new List<Enemy>();
            enemies.Add(new Enemy("Pepito", 30, 5));
            enemies.Add(new Enemy("Juancito", 50, 10));
            enemies.Add(new Enemy("Pablito", 100, 20));
        }

        private void Gameplay()
        {

            while(CheckEnemiesAlive() && player.IsAlive())
            {
                PlayerTurn();
                if(CheckEnemiesAlive())
                {
                    EnemyTurn();
                }
            }

            if(CheckEnemiesAlive())
            {
                Console.WriteLine("El jugador perdió");
            }
            else
            {
                Console.WriteLine("El jugador ganó");
            }
        }

        private bool CheckEnemiesAlive()
        {
            foreach(Enemy enemy in enemies)
            {
                if (enemy.IsAlive())
                {
                    return true;
                }
            }
            return false;
        }

        private void EnemyTurn()
        {
            foreach(Enemy enemy in enemies)
            {
                if(enemy.IsAlive())
                {
                    player.TakeDamage(enemy.Damage);
                    Console.WriteLine($"{enemy.Name} ataca a {player.Name} y le quita {enemy.Damage} de vida. Vida restante: {player.Life}");
                    if(!player.IsAlive())
                    {
                        Console.WriteLine($"{player.Name} ha muerto");
                    }
                }
            }
        }

        private void PlayerTurn()
        {
            bool valid = false;
            while (!valid)
            {
                Console.WriteLine($"Turno de {player.Name}. Tiene {player.Life} de vida y {player.Damage} de daño");
                Console.WriteLine("Introduce el número de la acción:");
                Console.WriteLine("1. Atacar");
                Console.WriteLine("2. Pasar el turno");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        AttackEnemy();
                        valid = true;
                        break;
                    case "2":
                        Console.WriteLine($"{player.Name} pasa el turno");
                        valid = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }
            }
        }

        private void AttackEnemy()
        {
            bool valid= false;
            while(!valid)
            {
                Console.WriteLine("Elige al enemigo que quieres atacar:");
                for(int i=0; i<enemies.Count; i++)
                {
                    Enemy enemy = enemies[i];
                    if (enemy.IsAlive())
                    {
                        Console.WriteLine($"{i}. {enemy.Name} - {enemy.Life}/{enemy.MaxLife}");
                    }
                    else
                    {
                        Console.WriteLine($"{i}. {enemy.Name} - Muerto");
                    }
                }
                
                int index=int.Parse(Console.ReadLine());
                if (index < 0 || index >= enemies.Count)
                {
                    Console.WriteLine("Enemigo inválido");
                }
                else if (!enemies[index].IsAlive())
                {
                    Console.WriteLine("El enemigo ya está muerto no puedes atacarlo");
                }
                else
                {
                    Enemy enemy = enemies[index];
                    enemy.TakeDamage(player.Damage);
                    Console.WriteLine($"{player.Name} ataca a {enemy.Name} y le quita {player.Damage} de vida. Vida restante: {enemy.Life}/{enemy.MaxLife}");
                    if(!enemy.IsAlive())
                    {
                        Console.WriteLine($"{enemy.Name} ha muerto");
                    }
                    valid = true;
                }
            }
        }

        private void CreatePlayer()
        {
            string name;
            int life;
            int damage;

            
            name = GetString("Introduce tu nombre:");
            life = GetInt("Introduce tu vida:");
            damage = GetInt("Introduce tu daño:");

            player = new Player(name, life, damage);
        }

        private int GetInt(string message)
        {
            int value = 0;
            bool valid = false;
            while (!valid)
            {
                Console.WriteLine(message);
                value = int.Parse(Console.ReadLine());

                if(value<0)
                {
                    Console.WriteLine("No puede ser negativo");
                }
                else if(value==0)
                {
                    Console.WriteLine("No puede ser cero");
                }
                else
                {
                    valid = true;
                }

            }
            return value;
        }

        private string GetString(string message)
        {
            string value = "";
            bool valid = false;
            while(!valid)
            {
                Console.WriteLine(message);
                value = Console.ReadLine();
                if(value!= "")
                {
                    valid = true;
                }
                else
                {
                    Console.WriteLine("No puede estar vacío");
                }
            }

            return value;
        }
    }
}
