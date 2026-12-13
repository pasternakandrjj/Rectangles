using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Rectangles.Models;

namespace Rectangles.Tests
{
    public class RectangleTests
    {
        [Fact]
        public async Task GenerateRectangles_StoresRequestedNumberWithinRanges()
        {
            using var factory = new RectanglesApiFactory();
            var client = factory.CreateClient();

            var response = await client.PostAsync("/Rectangle/GenerateRectangles?count=30", null);

            response.EnsureSuccessStatusCode();
            var generated = await response.Content.ReadFromJsonAsync<List<Rectangle>>();
            Assert.NotNull(generated);
            Assert.Equal(30, generated.Count);
            Assert.All(generated, r =>
            {
                Assert.InRange(r.X, 0, 5);
                Assert.InRange(r.Y, 0, 5);
                Assert.InRange(r.Width, 1, 10);
                Assert.InRange(r.Height, 1, 10);
            });

            using var scope = factory.Services.CreateScope();
            Assert.Equal(30, scope.ServiceProvider.GetRequiredService<RectanglesDbContext>().Rectangles.Count());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1001)]
        public async Task GenerateRectangles_RejectsInvalidCount(int count)
        {
            using var factory = new RectanglesApiFactory();
            var client = factory.CreateClient();

            var response = await client.PostAsync($"/Rectangle/GenerateRectangles?count={count}", null);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Get_ReturnsNewRectanglesRightAfterGeneration()
        {
            using var factory = new RectanglesApiFactory();
            var client = factory.CreateClient();

            Assert.Empty(await client.GetFromJsonAsync<List<Rectangle>>("/Rectangle/Get") ?? new());
            await client.PostAsync("/Rectangle/GenerateRectangles?count=5", null);

            var rectangles = await client.GetFromJsonAsync<List<Rectangle>>("/Rectangle/Get");
            Assert.Equal(5, rectangles?.Count);
        }

        [Fact]
        public async Task Intersect_ReturnsOnlyIntersectingRectangles()
        {
            using var factory = new RectanglesApiFactory();
            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<RectanglesDbContext>();
                db.Rectangles.AddRange(
                    new Rectangle { X = 0, Y = 0, Width = 2, Height = 2 },   // crossed by the segment
                    new Rectangle { X = 4, Y = 4, Width = 1, Height = 1 },   // far away
                    new Rectangle { X = 0, Y = 0, Width = 10, Height = 10 }); // contains the whole segment
                db.SaveChanges();
            }
            var client = factory.CreateClient();

            var result = await client.GetFromJsonAsync<List<Rectangle>>("/Rectangle/Intersect?x1=1&y1=1&x2=3&y2=1");

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.DoesNotContain(result, r => r.X == 4);
        }
    }
}
