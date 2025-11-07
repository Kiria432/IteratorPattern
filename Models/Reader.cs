namespace IteratorPattern.Models
{
    public class Reader
    {
        public void seeBooks(Library library)
        {
            IBookIterator iterator = library.CreateNumberator();
            while (iterator.HasNext())
            {
                Book book = iterator.Next();
                Console.WriteLine(book.Name);
            }
        }
    }
}
