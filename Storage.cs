public class GenericStorage<T>
{
    private readonly List<T> _items = new List<T>();

    public event EventHandler<T> ItemAdded = null!;

    public void Add(T item)
    {
        _items.Add(item);
        ItemAdded?.Invoke(this, item);
    }

    public IEnumerable<T> Items => _items;
}