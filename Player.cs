using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    internal class Player
    {
        private string name;
        private int life;
        private int damage;

        public string Name { get { return name; } }
        public int Damage { get { return damage; } }
        public int Life { get { return life; } }

        public Player(string name, int life, int damage)
        {
            this.name = name;
            this.life = life;
            this.damage = damage;
        }

        public void TakeDamage(int damage)
        {
            life -= damage;
            if (life < 0)
            {
                life = 0;
            }
        }

        public bool IsAlive()
        {
            return life > 0;
        }
    }
}
