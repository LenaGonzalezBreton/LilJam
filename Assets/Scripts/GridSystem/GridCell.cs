namespace GridSystem
{
    public class GridCell
    {
        public bool IsWalkable { get; set; } = true;
        public GridObject Occupant { get; set; }
    }
}