namespace IteratorPattern.Models
{
    public interface IBookIterator
    {
        bool HasNext();
        Book Next();
    }
}
