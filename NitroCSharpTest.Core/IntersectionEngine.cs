namespace NitroCSharpTest.Core;

public static class IntersectionEngine
{
    /// <summary>
    /// Finds the innermost intersection for each combination of rectangles found in the provided collection
    /// </summary>
    /// <param name="combinations">A collection of rectangle combinations whose intersections need to be found</param>
    /// <returns>Intersection results for each combination</returns>
    public static async IAsyncEnumerable<IntersectionResult> GetCombinationsIntersectionAsync(IAsyncEnumerable<List<Rectangle>> combinations)
    {
        await foreach(var combination in combinations){
            
            Rectangle intersection = GetSingleCombinationIntersection(combination);
            
            if (intersection != null)
                 yield return new IntersectionResult(combination, intersection);
        } 
    }
    
    /// <summary>
    /// Finds the rectangle that represents the innermost intersection of a combination of rectangles
    /// </summary>
    /// <param name="rectangles">The rectangle collection where we are looking for an intersection</param>
    /// <returns>A rectangle representing the intersection or null if none were found</returns>
    public static Rectangle GetSingleCombinationIntersection(List<Rectangle> rectangles)
    {
        if (rectangles == null || rectangles.Count == 0)
            return null;
        
        int x1 = rectangles.Max(r => r.X);
        int y1 = rectangles.Max(r => r.Y);
        int x2 = rectangles.Min(r => r.X + r.Width);
        int y2 = rectangles.Min(r => r.Y + r.Height);

        int width = x2 - x1;
        int height = y2 - y1;

        if (width > 0 && height > 0)
        {
            return new Rectangle { X = x1, Y = y1, Width = width, Height = height };
        }

        return null;
    }
}