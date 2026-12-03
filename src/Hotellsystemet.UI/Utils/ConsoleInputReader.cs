namespace Hotellsystemet.UI.Utils;

internal static class ConsoleInputReader
{
  public static int ReadIntRange()
  {
    while (true)
    {
      string userInput = Console.ReadLine() ?? "";

      if (int.TryParse(userInput, out int menuChoice))
      {
        return menuChoice;
      }
    }
  }
}
