namespace Rectangles.Models
{
    /// <summary>Axis-aligned rectangle: bottom-left corner (X, Y) plus width and height.</summary>
    public class Rectangle
    {
        public int Id { get; set; }

        public double X { get; set; }

        public double Y { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }
    }
}
