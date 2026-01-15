using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    public abstract class Character: IDamageable
    {
        protected string name;
        protected int life;
        protected int maxLife;
        protected int damage;

        public string Name { get { return name; } }
        public int Damage { get { return damage; } }
        public int Life { get { return life; } }
        public int MaxLife { get { return maxLife; } }

        public Character(string name, int life, int damage)
        {
            this.name = name;
            this.life = life;
            this.damage = damage;
            this.maxLife = life;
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
