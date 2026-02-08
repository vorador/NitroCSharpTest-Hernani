namespace NitroCSharpTest.Tests;

[TestFixture]
public class CombinationEngineTests
{
    [Test(Description = "When multiple list happy paths are provided, all of them are successful")]
    [TestCaseSource(typeof(HappyCombinationData), nameof(HappyCombinationData.SuccessCases))]
    public async Task WhenHappyPathThenWeAreHappy(
        string[] input, 
        int minElements, 
        int expectedCount, 
        string[][] expectedSamples)
    {
        var source = ToAsyncEnumerable(input);

        var results = await CombinationEngine.GetAllAsync(source, minElements).ToListAsync();

        Assert.Multiple(() =>
        {
            Assert.That(results, Has.Count.EqualTo(expectedCount), "Combination count doesn't match the expected count.");
            
            foreach (object[] sample in expectedSamples)
            {
                Assert.That(results, Has.Some.EquivalentTo(sample), 
                    $"Missing combination found: {string.Join(", ", sample)}");
            }
        });
    }

    [Test(Description = "When a list is provided with a null element, that element is skipped from combinations")]
    public async Task WhenNullElementsExistThenTheyAreSkipped()
    {
        var source = ToAsyncEnumerable(["A", null, "B"]);
        
        var results = await CombinationEngine.GetAllAsync(source, 1).ToListAsync();

        Assert.That(results, Has.Count.EqualTo(3));
        Assert.That(results.Any(r => r.Contains(null!)), Is.False);
    }
    
    [Test(Description = "When minElements is bigger than the list count, there are no possible combinations")]
    public async Task WhenMinElementsExceedTotalThenReturnsEmpty()
    {
        var source = ToAsyncEnumerable(["A", "B"]);
        const int minElements = 5;

        var results = await CombinationEngine.GetAllAsync(source, minElements).ToListAsync();

        Assert.That(results, Is.Empty);
    }

    [Test(Description = "When the user provides a CancellationTokenSource and Cancels, the correct Exception is thrown")]
    public void WhenUserCancelsThenOperationCanceledExceptionIsThrown()
    {
        var cts = new CancellationTokenSource();
        var source = ToAsyncEnumerable(Enumerable.Range(1, 100));

        cts.Cancel();

        Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await foreach (var _ in CombinationEngine.GetAllAsync(source, 1, cts.Token));
        });
    }
    
    private static async IAsyncEnumerable<T> ToAsyncEnumerable<T>(IEnumerable<T> source)
    {
        foreach (T item in source)
        {
            await Task.Yield();
            yield return item;
        }
    }
}