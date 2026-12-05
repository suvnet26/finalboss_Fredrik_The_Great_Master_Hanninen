using System.Globalization;

namespace Hotellsystemet.UI.Utils;

internal static class ConsoleInputReader
{
  private static string ReadLine(string prompt)
  {
    Console.Write(prompt);
    string userInput = Console.ReadLine() ?? "";

    return userInput.Trim();
  }

  public static string ReadNonEmptyText(string prompt)
  {
    while (true)
    {
      string userInput = ReadLine(prompt);
      if (userInput != "")
      {
        return userInput;
      }

      Console.WriteLine("Det här fältet kan inte vara tomt");
    }
  }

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

  public static DateOnly ReadDate(string prompt)
  {
    while (true)
    {
      // string userInput = ReadLine($"{prompt} (yyyy-MM-dd)");
      // if (
      //   DateOnly.TryParseExact(
      //     userInput,
      //     "yyyy-MM-dd",
      //     CultureInfo.InvariantCulture,
      //     DateTimeStyles.None,
      //     out DateOnly date
      //   )
      // )
      // {
      //   return date;
      // }
      return new DateOnly(2026, 2, 2);
    }
  }

  public static void WaitForAnyKey()
  {
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
  }
}
