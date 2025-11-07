namespace IteratorPattern.Models
{
    public interface IBookNumberable
    {
        IBookIterator CreateNumberator();
        int Count {  get; }
        Book this[int index] { get; }
    }
}
