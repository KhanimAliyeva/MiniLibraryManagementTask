namespace MiniLibraryManagementTask
{


    public class Ebook : Book
    {
        public Ebook(string title, string author, int year, string format) : base(title, author)
        {
            this.Year = year;
            this.Format = format;
        }

        public string Format { get; set; }


        public override void DisplayInfo()
        {
            Console.WriteLine($"Book name : {Title} , Author: {Author},, published at  {Year} , in {Format} format.");

        }

    }
}
