namespace GeometryCopy.Models
{
    /// <summary>
    /// One tile placed in a level. Type is one of: "block", "spike", "orb".
    /// X/Y are grid coordinates, not pixels. Y = 0 sits directly on the ground.
    /// </summary>
    public class TileData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string Type { get; set; } = "block";
    }
}
