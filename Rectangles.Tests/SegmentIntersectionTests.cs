using Rectangles.Models;
using Rectangles.Services;

namespace Rectangles.Tests
{
    public class SegmentIntersectionTests
    {
        // Rectangle from (0, 0) to (4, 2).
        private static readonly Rectangle Rect = new() { X = 0, Y = 0, Width = 4, Height = 2 };

        [Theory]
        [InlineData(-1, 1, 5, 1)]     // crosses two opposite edges
        [InlineData(-1, -1, 1, 1)]    // enters through a corner area
        [InlineData(2, 1, 6, 1)]      // starts inside, leaves through an edge
        [InlineData(1, 0.5, 3, 1.5)]  // completely inside
        [InlineData(1, 1, 1, 1)]      // single point inside
        [InlineData(-1, -1, 0, 0)]    // touches a corner
        [InlineData(1, 0, 3, 0)]      // lies on an edge without reaching a corner
        [InlineData(-2, 2, 6, 2)]     // runs along the top edge
        [InlineData(5, 3, -1, -3)]    // reversed direction
        public void Intersects_ReturnsTrue(double x1, double y1, double x2, double y2)
        {
            Assert.True(SegmentIntersection.Intersects(new Segment(x1, y1, x2, y2), Rect));
        }

        [Theory]
        [InlineData(-3, -1, -1, 3)]   // completely to the left
        [InlineData(0, 3, 4, 3)]      // parallel above
        [InlineData(5, 0, 5, 2)]      // parallel to the right
        [InlineData(3, 3, 6, 0.5)]    // passes near the corner but misses
        [InlineData(5, 5, 5, 5)]      // single point outside
        public void Intersects_ReturnsFalse(double x1, double y1, double x2, double y2)
        {
            Assert.False(SegmentIntersection.Intersects(new Segment(x1, y1, x2, y2), Rect));
        }
    }
}
