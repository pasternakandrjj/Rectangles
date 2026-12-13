using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Rectangles.Models;

namespace Rectangles.Services
{
    public class IntersectionService : IIntersectionService
    {
        private const string CacheKey = "rectangles";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

        private readonly RectanglesDbContext _context;
        private readonly IMemoryCache _cache;

        public IntersectionService(RectanglesDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IReadOnlyList<Rectangle>> GetRectanglesAsync(CancellationToken cancellationToken = default)
        {
            if (_cache.TryGetValue(CacheKey, out IReadOnlyList<Rectangle>? cached) && cached is not null)
                return cached;

            var rectangles = await _context.Rectangles.AsNoTracking().ToListAsync(cancellationToken);
            _cache.Set(CacheKey, (IReadOnlyList<Rectangle>)rectangles, CacheDuration);
            return rectangles;
        }

        /// <summary>
        /// Generates rectangles with the corner in [0, 5] x [0, 5] and sides from 1 to 10.
        /// </summary>
        public async Task<IReadOnlyList<Rectangle>> GenerateRectanglesAsync(int count, CancellationToken cancellationToken = default)
        {
            var random = Random.Shared;
            var rectangles = Enumerable.Range(0, count)
                .Select(_ => new Rectangle
                {
                    X = random.Next(0, 6),
                    Y = random.Next(0, 6),
                    Width = random.Next(1, 11),
                    Height = random.Next(1, 11),
                })
                .ToList();

            _context.Rectangles.AddRange(rectangles);
            await _context.SaveChangesAsync(cancellationToken);

            _cache.Remove(CacheKey);
            return rectangles;
        }

        public async Task<IReadOnlyList<Rectangle>> FindIntersectingAsync(Segment segment, CancellationToken cancellationToken = default)
        {
            double minX = Math.Min(segment.X1, segment.X2), maxX = Math.Max(segment.X1, segment.X2);
            double minY = Math.Min(segment.Y1, segment.Y2), maxY = Math.Max(segment.Y1, segment.Y2);

            // Cheap bounding-box filter in SQL, exact check in memory.
            var candidates = await _context.Rectangles
                .AsNoTracking()
                .Where(r => r.X <= maxX && r.X + r.Width >= minX && r.Y <= maxY && r.Y + r.Height >= minY)
                .ToListAsync(cancellationToken);

            return candidates.Where(r => SegmentIntersection.Intersects(segment, r)).ToList();
        }
    }
}
