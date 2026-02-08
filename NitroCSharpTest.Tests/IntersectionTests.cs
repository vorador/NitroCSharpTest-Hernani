namespace NitroCSharpTest.Tests;

[TestFixture]
public class IntersectionEngineTests
{
    [Test(Description = "When provided two intersecting rectangles, the expected intersection rectangle is returned")]
    public void WhenNormalIntersectionThenExpectedRectangleIsReturned()
    {
        var rects = new List<Rectangle>
        {
            new() { X = 50, Y = 50, Width = 100, Height = 100 },
            new() { X = 100, Y = 100, Width = 100, Height = 100 }
        };

        Rectangle result = IntersectionEngine.GetSingleCombinationIntersection(rects);

        Assert.Multiple(() =>
        {
            Assert.That(result.X, Is.EqualTo(100));
            Assert.That(result.Y, Is.EqualTo(100));
            Assert.That(result.Width, Is.EqualTo(50));
            Assert.That(result.Height, Is.EqualTo(50));
        });
    }

    [Test(Description = "When no rectangles intersect, the result is null (no intersection)")]
    public void WhenRectanglesDontIntersectThenReturnNull()
    {
        var rects = new List<Rectangle>
        {
            new() { X = 0, Y = 0, Width = 10, Height = 10 },
            new() { X = 20, Y = 20, Width = 10, Height = 10 }
        };

        Rectangle result = IntersectionEngine.GetSingleCombinationIntersection(rects);

        Assert.That(result, Is.Null);
    }
    
    [Test(Description = "When one rectangle is fully contained inside another, the resulting rectangle is equal to the smaller rectangle")]
    public void WhenOneRectangleIsContainedInAnotherThenTheIntersectionIsTheSmallerRectangle()
    {
        var bigRect = new Rectangle { X = 0, Y = 0, Width = 100, Height = 100 };
        var smallRect = new Rectangle { X = 20, Y = 20, Width = 10, Height = 10 };
        var rects = new List<Rectangle> { bigRect, smallRect };

        Rectangle result = IntersectionEngine.GetSingleCombinationIntersection(rects);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.X, Is.EqualTo(20));
            Assert.That(result.Y, Is.EqualTo(20));
            Assert.That(result.Width, Is.EqualTo(10));
            Assert.That(result.Height, Is.EqualTo(10));
        });
    }
    
    [Test(Description = "When multiple rectangles are contained inside each other, the resulting intersection is the smallest of them")]
    public void WhenMultipleRectanglesAreContainedThenItShouldBeTheSmallestOfThem()
    {
        var bigRect = new Rectangle { X = 0, Y = 0, Width = 100, Height = 100 };
        var smallRect = new Rectangle { X = 10, Y = 10, Width = 80, Height = 80 };
        var smallestRect = new Rectangle { X = 20, Y = 20, Width = 60, Height = 60 };
        var rects = new List<Rectangle> { bigRect, smallRect,  smallestRect };

        Rectangle result = IntersectionEngine.GetSingleCombinationIntersection(rects);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.X, Is.EqualTo(20));
            Assert.That(result.Y, Is.EqualTo(20));
            Assert.That(result.Width, Is.EqualTo(60));
            Assert.That(result.Height, Is.EqualTo(60));
        });
    }

    [Test(Description = "When streaming rectangles, the expected intersections are returned when all of them are evaluated")]
    public async Task WhenStreamingRectanglesThenResultIsStillAsExpected()
    {
        var validPair = new List<Rectangle> { 
            new() { X = 0, Y = 0, Width = 10, Height = 10 }, 
            new() { X = 5, Y = 5, Width = 10, Height = 10 } 
        };
        var invalidPair = new List<Rectangle> { 
            new() { X = 0, Y = 0, Width = 1, Height = 1 }, 
            new() { X = 10, Y = 10, Width = 1, Height = 1 } 
        };

        var results = new List<IntersectionResult>();
        await foreach (IntersectionResult res in IntersectionEngine.GetCombinationsIntersectionAsync(MockInput()))
            results.Add(res);

        Assert.That(results, Has.Count.EqualTo(1));
        Assert.That(results[0].Intersection.Width, Is.EqualTo(5));
        return;

        async IAsyncEnumerable<List<Rectangle>> MockInput()
        {
            yield return validPair;
            yield return invalidPair;
            await Task.CompletedTask;
        }
    }
}