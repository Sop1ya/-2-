using System;
using System.Collections.Generic;

using System.Text;
using System.Threading.Tasks;

namespace кр_за_2_сем
{
    internal class ExpensiveQuestFilter: IFilter<Quest>
    {
        public bool IsMatch(Quest quest)
        {
            return quest.Reward >= 200;
        }
    }
}
