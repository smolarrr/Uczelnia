using System.Globalization;
using CsvHelper;

namespace Wpr.Lab10.Bestiary;

public class TileLoader
{
    public List<Tile> Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Data", "tiles.csv");
        List<Tile> tiles = new List<Tile>();

        using (StreamReader reader = new StreamReader(path))
        using (CsvReader csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            foreach (Tile tile in csv.GetRecords<Tile>())
                tiles.Add(tile);
        }

        return tiles;
    }
}