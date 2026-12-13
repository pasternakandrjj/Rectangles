using Microsoft.AspNetCore.Mvc;
using Rectangles.Models;
using Rectangles.Services;

namespace Rectangles.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RectangleController : ControllerBase
    {
        public const int MaxGenerateCount = 1000;

        private readonly IIntersectionService _intersectionService;

        public RectangleController(IIntersectionService intersectionService)
        {
            _intersectionService = intersectionService;
        }

        /// <summary>All stored rectangles.</summary>
        [HttpGet("Get")]
        public Task<IReadOnlyList<Rectangle>> GetAsync(CancellationToken cancellationToken)
        {
            return _intersectionService.GetRectanglesAsync(cancellationToken);
        }

        /// <summary>Generates random rectangles and stores them.</summary>
        [HttpPost("GenerateRectangles")]
        public async Task<ActionResult<IReadOnlyList<Rectangle>>> GenerateRectanglesAsync(
            CancellationToken cancellationToken, int count = 25)
        {
            if (count < 1 || count > MaxGenerateCount)
                return ValidationProblem($"count must be between 1 and {MaxGenerateCount}.");

            return Ok(await _intersectionService.GenerateRectanglesAsync(count, cancellationToken));
        }

        /// <summary>Rectangles that have at least one common point with the segment (x1, y1) - (x2, y2).</summary>
        [HttpGet("Intersect")]
        public Task<IReadOnlyList<Rectangle>> GetIntersectingRectanglesAsync(
            double x1, double y1, double x2, double y2, CancellationToken cancellationToken)
        {
            return _intersectionService.FindIntersectingAsync(new Segment(x1, y1, x2, y2), cancellationToken);
        }
    }
}
