using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    public class Player : Character
    {

        public Player(string name, int life, int damage) : base(name, life, damage)
        {
        }

        public void UsePotion(Potion potion)
        {
            Heal(potion.HealAmount);
            inventory.Remove(potion);
        }

        private void Heal(int amount)
        {
            life += amount;
            if (life > maxLife)
            {
                life = maxLife;
            }
        }
    }
}
