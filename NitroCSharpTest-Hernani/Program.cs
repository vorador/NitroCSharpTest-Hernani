using NitroCSharpTest.Core;

namespace NitroCSharpTest_Hernani;

internal static class Program
{
    public static async Task Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.WriteLine("Unsupported number of arguments detected. Please supply only the file name to look for rectangles");
            return;
        }
        
        var rectReader = new RectangleReader();
        List<Rectangle> rectangles;
        
        try
        {
            rectangles = await rectReader.GetFromFileAsync(args[0], 10).ToListAsync();
        }
        catch (RectangleIoException)
        {
            Console.WriteLine("Rectangles were not readable.");
            return;
        }
        catch (RectangleParseException)
        {
            Console.WriteLine("Rectangles were not parseable.");
            return;
        }

        if (rectangles is { Count: 0 })
        {
            Console.WriteLine("No rectangles found in file.");
            return;
        }

        PrintInput(rectangles);

        var combinations = CombinationEngine.GetAllAsync(rectangles.ToAsyncEnumerable(), 2);
        var results = IntersectionEngine.GetCombinationsIntersectionAsync(combinations);
        
        Console.WriteLine("");
        
        await PrintOutput(results);
    }

    private static void PrintInput(List<Rectangle> rectangles)
    {
        Console.WriteLine("Input:");
        
        foreach (Rectangle rectangle in rectangles)
            Console.WriteLine($"\t{rectangle.Id}: " +
                              $"Rectangle at ({rectangle.X},{rectangle.Y}), w={rectangle.Width}, h={rectangle.Height}.");
    }
    
    private static async Task PrintOutput(IAsyncEnumerable<IntersectionResult> results)
    {
        Console.WriteLine("Intersections");
        
        var counter = 0;
        await foreach (IntersectionResult result in results)
        {
            PrintIntersectionResult(result.Combination, result.Intersection);
            counter++;
        }
        
        if(counter == 0)
            Console.WriteLine("\tNo Intersection found.");
    }

    private static void PrintIntersectionResult(List<Rectangle> combo, Rectangle intersection)
    {
        var ids = combo.Select(r => r.Id).ToList();

        string rectangleIds = ids.Count == 2
            ? $"{ids[0]} and {ids[1]}"
            : string.Join(", ", ids.Take(ids.Count - 1)) + " and " + ids.Last();

        Console.WriteLine($"\tBetween rectangle {rectangleIds} " +
                          $"at ({intersection.X},{intersection.Y}), w={intersection.Width}, h={intersection.Height}.");
    }
}