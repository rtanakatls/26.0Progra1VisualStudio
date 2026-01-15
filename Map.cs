using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra1260
{
    internal class Map
    {

        private List<Node> nodes;

        public List<Node> Nodes { get { return nodes; } }

        public Map()
        {
            nodes= new List<Node>();
        }

        public void AddNode(Node node)
        {
            nodes.Add(node);
        }
    }
}
