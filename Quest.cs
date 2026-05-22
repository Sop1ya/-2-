using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр_за_2_сем
{
    internal class Quest
    {
        public string Name { get; private set; }
        public string Status { get; private set; }
        public int Reward { get; private set; }

        public Quest(string name, string status, int reward)
        {
            Name = name;
            Status = status;
            Reward = reward;
        }

        public override string ToString()
        {
            return $"{Name} | {Status} | {Reward}";
        }




    }
}
