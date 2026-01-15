using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    public class Menu
    {
        private Map map;
        private int currentNodeIndex;
        private Player player;

        public void Execute()
        {
            CreateMap();
            CreatePlayer();
            MapProgression();
        }

        private void CreateMap()
        {
            map = new Map();
            List<Enemy> enemies = new List<Enemy>();
            enemies.Add(new Enemy("Pepito", 30, 5));
            enemies.Add(new Enemy("Juancito", 50, 10));
            enemies.Add(new Enemy("Pablito", 100, 20));
            Node node = new Node("Nodo inicial",enemies);
            map.AddNode(node);
            enemies=new List<Enemy>();
            enemies.Add(new Enemy("Pedrito", 30, 5));
            enemies.Add(new Enemy("Ricardito", 50, 10));
            node = new Node("Nodo intermedio", enemies);
            map.AddNode(node);

            enemies = new List<Enemy>();
            enemies.Add(new Enemy("Dieguito", 30, 5));
            node = new Node("Nodo final",enemies);
            map.AddNode(node);
        }


        private void MapProgression()
        {
            currentNodeIndex = 0;
            while(currentNodeIndex < map.Nodes.Count)
            {
                Node currentNode = map.Nodes[currentNodeIndex];
                Console.WriteLine("Lista de nodos:");
                foreach(Node node in map.Nodes)
                {
                    if (currentNode == node)
                    {
                        Console.Write($"[P]");
                    }
                    else
                    {
                        Console.Write($"[ ]");
                    }
                }

                Console.WriteLine();
                Console.WriteLine($"Has llegado a {currentNode.Name}");

                Gameplay(currentNode);
                currentNodeIndex++;
            }

            if (player.IsAlive())
            {
                Console.WriteLine("Ganaste el juego");
            }
            else
            {
                Console.WriteLine("Perdiste el juego");
            }
        }

        private void Gameplay(Node node)
        {

            while(CheckEnemiesAlive(node.Enemies) && player.IsAlive())
            {
                PlayerTurn(node.Enemies);
                if(CheckEnemiesAlive(node.Enemies))
                {
                    EnemyTurn(node.Enemies);
                }
            }

        }

        private bool CheckEnemiesAlive(List<Enemy> enemies)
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

        private void EnemyTurn(List<Enemy> enemies)
        {
            foreach(Enemy enemy in enemies)
            {
                if(enemy.IsAlive())
                {
                    TakeDamage(enemy,player);
                }
            }
        }

        private void TakeDamage(Character origin, Character target)
        {
            Attack(target, origin.Damage);
            Console.WriteLine($"{origin.Name} ataca a {target.Name} y le quita {origin.Damage} de vida. Vida restante: {target.Life}/{target.MaxLife}");
            if (!target.IsAlive())
            {
                Console.WriteLine($"{target.Name} ha muerto");
            }
        }

        private void CheckInventory()
        {
            foreach(Item item in player.Inventory)
            {
                switch(item)
                {
                    case Potion healthPotion:
                        Console.WriteLine($"Poción de vida: Restaura {healthPotion.HealAmount} de vida");
                        break;
                    default:
                        Console.WriteLine("Item desconocido");
                        break;
                }
            }
        }

        private void Attack(IDamageable target, int damage)
        {
            target.TakeDamage(damage);
        }

        private void PlayerTurn(List<Enemy> enemies)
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
                        AttackEnemy(enemies);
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

        private void AttackEnemy(List<Enemy> enemies)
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
                    TakeDamage(player, enemies[index]);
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
