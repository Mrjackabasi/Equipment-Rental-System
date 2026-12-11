
using Equipment_Renatal_System.Repositories.Interfaces;

namespace Equipment_Renatal_System.DataAcces
{
    public class InMemoryStorage<T> : IStorage<T>
    {
        private readonly List<T> _items = new List<T>();

        public List<T> GetAll()
        {
            return new List<T>(_items);
        }

        public void Save(List<T> items)
        {
            _items.Clear();

            foreach (T item in items)
            {
                _items.Add(item);
            }
        }
    }
}
