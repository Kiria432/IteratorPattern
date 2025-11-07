namespace IteratorPattern.Models
{
    public class Library : IBookNumberable
    {
        private Book[] books;
        public Library()
        {
            books = new Book[]
            {
                new Book { Name = "111" },
                new Book { Name = "222" },
                new Book { Name = "333" }
            };
        }
        public int Count
        {
            get { return books.Length; }
        }
        public Book this[int index]
        {
            get
            {
                return books[index];
            }
        }
        public IBookIterator CreateNumberator()
        {
            return new LibraryNumberator(this);
        }
    }
}
