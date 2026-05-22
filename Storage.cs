using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр_за_2_сем
{
    public delegate void QuestHandler<T>(T item, string message);
    
    internal class Storage<T>
    {
        private List<T> items = new List<T>();

        public event QuestHandler<T> OnItemAdded;
        public event QuestHandler<T> OnItemSelected;

        public void Add(T item)
        {
            items.Add(item);
            if (OnItemAdded != null)
                OnItemAdded(item, $"Квест добавлен: {item}");
        }

        public List<T> GetAll()
        {
            return items;
        }
        
        public void SelectItem(T item, string message)
        {
            if (OnItemSelected != null)
                OnItemSelected(item, message);
        }
    }
}
