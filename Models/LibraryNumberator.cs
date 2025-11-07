namespace IteratorPattern.Models
{
    public class LibraryNumberator : IBookIterator
    {
        IBookNumberable aggregate;
        int index = 0;
        public LibraryNumberator(IBookNumberable a)
        {
            aggregate = a;
        }
        public bool HasNext()
        {
            return index < aggregate.Count;
        }
        public Book Next()
        {
            return aggregate[index++];
        }
    }
}
