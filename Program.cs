namespace MiniLibraryManagementTask;

public class Program
{
    static void Main(string[] args)
    {

        string choice;
        Library library = new Library(10);
        int index = 0;
        bool isexit = true;

        while (isexit)
        {
            Console.WriteLine("\n------Menu------");
            Console.WriteLine("\n1 - Add Book");
            Console.WriteLine("2 - Show Books");
            Console.WriteLine("3 - Exit");
            Console.Write("Choose an option: ");
            choice = Console.ReadLine();


            switch (choice)
            {
                case "1":
                    Console.WriteLine("Select type: 1-Book  2-EBook  3-SpecialBook");
                    string typeChoice = Console.ReadLine();

                    Console.Write("Enter title: ");
                    string title = Console.ReadLine().FirstLetterUpper();
                    if (string.IsNullOrEmpty(title))
                    {
                        continue;
                    }

                    Console.Write("Enter author: ");
                    string author = Console.ReadLine().FirstLetterUpper();

                    Console.Write("Enter year: ");
                    int year = int.Parse(Console.ReadLine());

                    if (typeChoice == "1")
                    {
                        library[index++] = new Book(title, author) { Year = year };
                    }
                    else if (typeChoice == "2")
                    {
                        Console.Write("Enter format (PDF, EPUB...): ");
                        string format = Console.ReadLine();
                        library[index++] = new Ebook(title, author, year, format);
                    }
                    else if (typeChoice == "3")
                    {
                        Console.Write("Enter special feature: ");
                        string feature = Console.ReadLine();
                        library[index++] = new SpecialBook(title, author, year, feature);
                    }
                    else
                    {
                        Console.WriteLine("Invalid type!");
                    }
                    break;


                case "2":
                    Console.WriteLine("Books:");
                    for (int i = 0; i < library.Count; i++)
                    {
                        if (library[i] != null)
                        {
                            library[i].DisplayInfo();
                        }
                    }
                    break;

                case "3":
                    isexit = false;
                    break;

                default:
                    Console.WriteLine("Invalid input . Try again later.");
                    break;
            }
        }

        Book.ShowTotalBooks();
    }
}

public static class StringExtension
{
    public static string FirstLetterUpper(this string str)
    {
        if (string.IsNullOrEmpty(str))
        {
            return str;
        }
        return char.ToUpper(str[0]) + str.Substring(1);
    }
}
