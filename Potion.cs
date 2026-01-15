using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    public class Potion : Item
    {

        

        protected int healAmount;
        public int HealAmount { get { return healAmount; } }

        public Potion(string name, int healAmount) : base(name)
        {
            this.healAmount = healAmount;
        }
    }
}
