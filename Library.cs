namespace MiniLibraryManagementTask
{
    public class Library
    {

        private Book[] books;

        public Library(int size)
        {
            books = new Book[size];
        }


        public Book this[int index]
        {
            get { return books[index]; }
            set { books[index] = value; }
        }

        public int Count => books.Length;




    }
}
