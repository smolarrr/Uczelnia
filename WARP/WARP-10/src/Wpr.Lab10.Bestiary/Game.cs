using Spectre.Console;
namespace Wpr.Lab10.Bestiary;

public class Game
{
    private List<Monster> monsters;
    private List<Tile> tiles;
    private MapRenderer renderer;
    private Player player;
    private bool playing;

    public Game()
    {
        monsters = new MonsterLoader().Load();
        tiles = new TileLoader().Load();
        renderer = new MapRenderer();
        player = new Player(1, 1);
        playing = true;
    }

    public void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (playing)
        {
            // Console.Clear();
            AnsiConsole.Clear();
            renderer.Draw(player, monsters, tiles);
            Console.WriteLine("Strzałki/WASD — ruch | Q — koniec");
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Q) playing = false;
            else
            {
                player.Move(key);
                ShowEncounter();
            }
        }
    }

    private void ShowEncounter()
    {
        Monster? monster = FindMonster(player.X, player.Y);
        Tile? tile = FindTile(player.X, player.Y);

        if (monster != null)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Assets", "Monsters", monster.ImageFile);

            AnsiConsole.MarkupLine("\n[bold yellow]Spotkanie: " +Markup.Escape(monster.Name) + "[/]");
            AnsiConsole.MarkupLine("HP: [bold red]" + monster.Health + "[/]");
            AnsiConsole.MarkupLine("Zagrożenie: " + Markup.Escape(monster.Threat));
            if (File.Exists(path))
            {
                CanvasImage image = new CanvasImage(path).MaxWidth(16);
                AnsiConsole.Write(image);
            }
            else
            {
                AnsiConsole.MarkupLine("[grey]Brak obrazka: " + Markup.Escape(monster.ImageFile) + "[/]");
            }
            Console.ReadKey(true);
        }
        else if (tile != null)
        {
        AnsiConsole.Write(new Text($"\nTeren: {tile.Type}\n",new Style(foreground: renderer.TileColor(tile.Type))));
            Console.ReadKey(true);
        }
    }

    private Monster? FindMonster(int x, int y)
    {
        foreach (Monster monster in monsters)
        {
            if (monster.X == x && monster.Y == y) return monster;
        }

        return null;
    }
        private Tile? FindTile(int x, int y)
    {
        foreach (Tile tile in tiles)
        {
            if (tile.X == x && tile.Y == y) return tile;
        }

        return null;
    }
}
