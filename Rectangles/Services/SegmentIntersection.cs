using Rectangles.Models;

namespace Rectangles.Services
{
    public static class SegmentIntersection
    {
        /// <summary>
        /// True when the segment has at least one common point with the closed rectangle:
        /// it crosses or touches an edge, runs along an edge, or lies completely inside.
        /// Uses Liang–Barsky clipping of the segment against the rectangle.
        /// </summary>
        public static bool Intersects(Segment segment, Rectangle rectangle)
        {
            double minX = rectangle.X, maxX = rectangle.X + rectangle.Width;
            double minY = rectangle.Y, maxY = rectangle.Y + rectangle.Height;

            double dx = segment.X2 - segment.X1;
            double dy = segment.Y2 - segment.Y1;

            double tEnter = 0, tExit = 1;

            return Clip(-dx, segment.X1 - minX, ref tEnter, ref tExit)
                && Clip(dx, maxX - segment.X1, ref tEnter, ref tExit)
                && Clip(-dy, segment.Y1 - minY, ref tEnter, ref tExit)
                && Clip(dy, maxY - segment.Y1, ref tEnter, ref tExit);
        }

        // Narrows [tEnter, tExit] for one boundary: p * t <= q.
        private static bool Clip(double p, double q, ref double tEnter, ref double tExit)
        {
            if (p == 0)
            {
                // Parallel to this boundary: inside the half-plane or not at all.
                return q >= 0;
            }

            double t = q / p;
            if (p < 0)
            {
                if (t > tExit) return false;
                if (t > tEnter) tEnter = t;
            }
            else
            {
                if (t < tEnter) return false;
                if (t < tExit) tExit = t;
            }

            return true;
        }
    }
}
