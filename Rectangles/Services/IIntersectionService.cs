using Rectangles.Models;

namespace Rectangles.Services
{
    public interface IIntersectionService
    {
        Task<IReadOnlyList<Rectangle>> GetRectanglesAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Rectangle>> GenerateRectanglesAsync(int count, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Rectangle>> FindIntersectingAsync(Segment segment, CancellationToken cancellationToken = default);
    }
}
