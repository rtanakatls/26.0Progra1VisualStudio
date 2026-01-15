using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    internal class Node
    {
        private List<Enemy> enemies;

        public List<Enemy> Enemies { get { return enemies; } }

        public Node(List<Enemy> enemies)
        {
            this.enemies = enemies;
        }
    }
}
