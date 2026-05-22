using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр_за_2_сем
{
    internal class LazyQuestEnumerable
    {
        private List<Quest> quests;              
        private IFilter<Quest> filter;           
        private Storage<Quest> storage;          

        public LazyQuestEnumerable(List<Quest> allQuests, IFilter<Quest> questFilter, Storage<Quest> questStorage)
        {
            quests = allQuests;
            filter = questFilter;
            storage = questStorage;
        }

        public void ProcessSelected()
        {
            foreach (Quest quest in quests)
            {
                if (filter.IsMatch(quest))
                {
                    storage.SelectItem(quest, $"Выбран квест: {quest}");

                    if (filter is ActiveQuestFilter)
                        Console.WriteLine($"    -> Активный квест: {quest}");
                    else if (filter is ExpensiveQuestFilter)
                        Console.WriteLine($"    -> Дорогой квест: {quest}");
                }
            }
        }
    }
}

