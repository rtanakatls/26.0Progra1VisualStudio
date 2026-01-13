using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    internal class Enemy
    {
        private string name;
        private int life;

        public string Name { get { return name; } }

        public Enemy(string name, int life)
        {
            this.name = name;
            this.life = life;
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
