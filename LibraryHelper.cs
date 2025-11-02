namespace MiniLibraryManagementTask
{
    public class LibraryHelper
    {

        public static void UpdateTitle(ref string oldTitle, out string newTitle)
        {
            Console.WriteLine("Enter new Title:");
            newTitle = Console.ReadLine();
            oldTitle = newTitle;
        }

    }
}
