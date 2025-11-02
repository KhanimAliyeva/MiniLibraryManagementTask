namespace MiniLibraryManagementTask
{
    public class Book
    {
        private string title;
        private string author;
        public int Year { get; set; }
        public readonly string LibraryName = "City Library";
        public const int MaxBooks = 100;
        public static int TotalBooks = default;

        public Book(string title, string author)
        {
            this.title = title;
            this.author = author;
            TotalBooks++;
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Author
        {
            get { return author; }
            set { author = value; }
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Book name : {Title} , Author: {Author},, published at  {Year}.");
        }

        public static void ShowTotalBooks()
        {
            Console.WriteLine($"Number of total books is : {TotalBooks}.");
        }



    }
}
