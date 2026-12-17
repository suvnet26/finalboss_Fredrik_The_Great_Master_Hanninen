using Hotellsystemet.UI.interfaces;
using Hotellsystemet.UI.Utils;

namespace Hotellsystemet.UI;

public class MainMenu(List<IMenuOption> subMenus) : IMenuOption
{
  public string Title { get; } = "MENU";
  private readonly List<IMenuOption> _subMenus = subMenus;

  public void Run()
  {
    while (true)
    {
      Console.Clear();
      Console.WriteLine("MENU");

      for (int i = 0; i < _subMenus.Count; i++)
      {
        Console.WriteLine($"{i + 1}: {_subMenus[i].Title}");
      }

      int menuChoice = ConsoleInputReader.ReadIntRange();

      _subMenus[menuChoice - 1].Run();
    }
  }
}
