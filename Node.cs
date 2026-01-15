using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    internal class Node
    {
        private string name;
        private List<Enemy> enemies;

        public List<Enemy> Enemies { get { return enemies; } }
        public string Name { get { return name; } }

        public Node(string name, List<Enemy> enemies)
        {
            this.name = name;
            this.enemies = enemies;
        }
    }
}
