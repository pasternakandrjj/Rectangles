# Rectangles – segment / rectangle intersection API

An ASP.NET Core Web API that generates random axis-aligned rectangles, stores them in SQL Server and returns the rectangles that a given line segment intersects.

Originally a 2024 test assignment; later upgraded to .NET 10, with an exact intersection algorithm, cache invalidation and a test suite that runs without a database server.

## What it does

| Endpoint | Description |
|---|---|
| `POST /Rectangle/GenerateRectangles?count=25` | Generates `count` random rectangles (1–1000, default 25), saves them and returns them |
| `GET /Rectangle/Get` | Returns all stored rectangles (cached in memory for 5 minutes, cleared after each generation) |
| `GET /Rectangle/Intersect?x1=&y1=&x2=&y2=` | Returns the rectangles that have at least one common point with the segment `(x1, y1) → (x2, y2)` |

### Rectangle model

A rectangle is stored as its corner `(X, Y)` plus `Width` and `Height`. Generated values:

- `X`, `Y` – random integers from 0 to 5;
- `Width`, `Height` – random integers from 1 to 10.

### Intersection algorithm

1. **Bounding-box pre-filter in SQL.** Only rectangles that overlap the segment's bounding box are loaded (index on `X, Y`).
2. **Exact check** with **Liang–Barsky clipping** (`SegmentIntersection.Intersects`): the segment is clipped against the four sides of the closed rectangle; if anything is left, they intersect.

This covers all cases: crossing an edge, touching a corner, running along an edge, a segment completely inside the rectangle, and a zero-length segment (a point).

## Tech stack

- .NET 10, ASP.NET Core Web API (controllers), Swagger / Swashbuckle, ProblemDetails
- Entity Framework Core 10 + SQL Server (code-first migrations)
- `IMemoryCache`
- xUnit, `WebApplicationFactory`, SQLite in-memory for integration tests
- Docker, GitHub Actions

## Project structure

```
Rectangles/
├── Controllers/RectangleController.cs   # HTTP endpoints, input validation
├── Services/
│   ├── IntersectionService.cs           # generation, caching, SQL pre-filter
│   └── SegmentIntersection.cs           # Liang–Barsky segment/rectangle test
├── Models/Rectangle.cs, Segment.cs
├── RectanglesDbContext.cs
└── Migrations/
Rectangles.Tests/
├── SegmentIntersectionTests.cs          # unit tests for the geometry
├── RectangleTests.cs                    # API integration tests
└── RectanglesApiFactory.cs              # test host with in-memory SQLite
```

## How to run

**Prerequisites:** .NET 10 SDK and SQL Server. The default connection string in `Rectangles/appsettings.json` uses **SQL Server LocalDB** (Windows):

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LocalTestDB;Trusted_Connection=True;"
```

Any other SQL Server works too: override the connection string with user secrets or an environment variable, for example:

```bash
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=RectanglesDB;User Id=sa;Password=<password>;TrustServerCertificate=True"
```

```bash
# 1. Create the database
dotnet tool install --global dotnet-ef   # if not installed
cd Rectangles
dotnet ef database update

# 2. Run the API
dotnet run
```

3. Open Swagger at `https://localhost:7206/swagger` (Development environment), call `POST /Rectangle/GenerateRectangles`, then try `Intersect`, for example:

```
GET /Rectangle/Intersect?x1=0&y1=0&x2=10&y2=10
```

### Docker

```bash
docker build -f Rectangles/Dockerfile -t rectangles-api .
docker run -p 8080:8080 -e ConnectionStrings__DefaultConnection="<connection string>" rectangles-api
```

## Tests

```bash
dotnet test
```

No database server is needed: integration tests start the API in memory with an isolated SQLite in-memory database per test.

- `SegmentIntersectionTests` – 14 cases: crossing, corner touch, segment on an edge, segment inside, point inside/outside, parallel misses, near misses.
- `RectangleTests` – generation stores the requested number of rectangles within the expected ranges, invalid `count` returns `400`, `Get` sees new rectangles immediately (cache invalidation), `Intersect` returns only intersecting rectangles.

GitHub Actions (`.github/workflows/build.yml`) builds the solution and runs the tests on every push and pull request.

## What I would improve next

- A spatial index (SQL Server `geometry`) for very large numbers of rectangles.
- Pagination for `Get`.
- Integration tests against a real SQL Server (Testcontainers) in addition to SQLite.
- A `docker-compose.yml` with SQL Server for one-command local setup.
