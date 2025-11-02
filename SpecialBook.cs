namespace MiniLibraryManagementTask
{
    public sealed class SpecialBook : Book
    {
        public string SpecialFeature { get; set; }

        public SpecialBook(string title, string author, int year, string specialFeature) : base(title, author)
        {
            this.Year = year;
            SpecialFeature = specialFeature;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Book name : {Title} , Author: {Author},, published at  {Year} , with {SpecialFeature} feature.");
        }
    }
}
