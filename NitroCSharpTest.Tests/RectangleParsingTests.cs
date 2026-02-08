namespace NitroCSharpTest.Tests;

public class RectangleParsingTests
{
    [Test(Description = "When the parser is unable to read any valid json, RectangleParseException is thrown")]
    public void WhenInvalidJsonIsPresentThenThrowsRectangleParseException()
    {
        var reader = new RectangleReader();
        
        Assert.ThrowsAsync<RectangleParseException>(async () => await reader.GetFromStringAsync("ctangle\": 0}]} ", 10).ToListAsync());
    }

    [Test(Description = "When no rectangles are present, return 0 rectangles")]
    public async Task WhenRectanglesAreNotPresentThenReturnZero()
    {
        var reader = new RectangleReader();
        
        var results = await reader.GetFromStringAsync("{ \"other\": [] }", 10).ToListAsync();
        
        Assert.That(results, Is.Empty);
    }

    [Test(Description = "When invalid rectangles are present, return 0 rectangles")]
    public async Task WhenInvalidRectanglesArePresentThenReturnZero()
    {
        var reader = new RectangleReader();
        
        var results = await reader.GetFromStringAsync("{ \"rects\": [ { \"badrectangle\": 0}]} ", 10).ToListAsync();
        
        Assert.That(results, Is.Empty);
    }
    
    [Test(Description = "When valid rectangle structure is present, but doesn't contain any rectangles, return 0 rectangles")]
    public async Task WhenZeroRectanglesArePresentThenReturnZero()
    {
        var reader = new RectangleReader();
       
        var results = await reader.GetFromStringAsync("{ \"rects\": [] }", 10).ToListAsync();
        
        Assert.That(results, Is.Empty);
    }

    [Test(Description = "When two rectangles are present, two rectangles are returned")]
    public async Task WhenTwoRectanglesArePresentThenReturnTwoRectangles()
    {
        const string jsonString = 
            """
              {
                "rects": [
                  {"x": 100, "y": 100, "w": 250, "h": 80 },
                  {"x": 120, "y": 200, "w": 250, "h": 150 }
                ]
              }
            """;
        var reader = new RectangleReader();
       
        var results = await reader.GetFromStringAsync(jsonString, 10).ToListAsync();
        
        Assert.That(results, Has.Count.EqualTo(2));
    }
}