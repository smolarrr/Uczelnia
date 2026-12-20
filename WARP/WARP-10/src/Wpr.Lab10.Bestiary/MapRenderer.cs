using Spectre.Console;
namespace Wpr.Lab10.Bestiary;

public class MapRenderer
{
    public void Draw(Player player, List<Monster> monsters, List<Tile> tiles)
    {
        Canvas canvas = new Canvas(24, 12);

        for (int y = 0; y < 12; y++)
        {
            for (int x = 0; x < 24; x++)
            {
                canvas.SetPixel(x, y, TileColor(TileType.Floor));;
            }
        }

        for (int x = 0; x < 24; x++)
        {
            canvas.SetPixel(x, 0, Color.Blue);
            canvas.SetPixel(x, 11, Color.Blue);
        }

        for (int y = 0; y < 12; y++)
        {
            canvas.SetPixel(0, y, Color.Blue);
            canvas.SetPixel(23, y, Color.Blue);
        }
        foreach (Tile tile in tiles)
        {
            canvas.SetPixel(tile.X * 2, tile.Y, TileColor(tile.Type));
        }
        foreach (Monster monster in monsters)
        {
            canvas.SetPixel(
                monster.X * 2,
                monster.Y,
                ThreatColor(monster.Threat));
        }

        canvas.SetPixel(player.X * 2, player.Y, Color.Cyan1);

        AnsiConsole.Write(canvas);
    }

    private Monster? FindMonster(int x, int y, List<Monster> monsters)
    {
        foreach (Monster monster in monsters)
        {
            if (monster.X == x && monster.Y == y) return monster;
        }

        return null;
    }

    private Color ThreatColor(string threat)
    {
        if (threat == "niski") return Color.Green;
        if (threat == "średni")
{
            return Color.Yellow;
        }
        else
        {
            return Color.Red;
        }
    }

    public Color TileColor(TileType type)
    {
        return type switch
        {
            TileType.Floor => Color.Grey,
            TileType.Water => Color.Blue,
            TileType.Lava => Color.Red,
            TileType.Wall => Color.Grey23,
            _ => Color.Grey
        };
    }
}
