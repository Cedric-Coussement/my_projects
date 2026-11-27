namespace BibJe_Coussement_Cedric_Final
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool keeprunning = true;
            do
            {
                try
                {
                    Library myLibrary = new Library("Semester\n");
                    myLibrary.LibraryMenu();
                }
                catch (Exception e)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"" +
                        $"Het programma is gecrasht!" +
                        $"\nFout: {e.Message}");
                    Console.ResetColor();
                }
                keeprunning = false;
            } while (keeprunning);
        } 
    }
}
