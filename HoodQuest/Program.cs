using HoodQuest.UI;
using System.Text;

namespace HoodQuest;

internal class Program
{
    static void Main()
    {
        Console.OutputEncoding = Console.InputEncoding = Encoding.UTF8;

        try
        {
            using var menuManager = new MenuManager();
            menuManager.ShowMainMenu();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n❌ An unexpected error occurred: {ex.Message}");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}