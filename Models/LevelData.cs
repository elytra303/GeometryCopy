using System.Collections.Generic;

namespace GeometryCopy.Models
{
    public class LevelData
    {
        public string Name { get; set; } = "Новый уровень";
        public List<TileData> Tiles { get; set; } = new();
    }
}
