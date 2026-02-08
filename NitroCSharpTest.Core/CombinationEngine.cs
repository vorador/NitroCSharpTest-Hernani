using System.Runtime.CompilerServices;

namespace NitroCSharpTest.Core;

public static class CombinationEngine
{
    /// <summary>
    /// Generates all possible combinations for our source that have at least minElements
    /// </summary>
    /// <param name="source">The source of our combination items.</param>
    /// <param name="minElements">Minimum elements needed to yield combinations</param>
    /// <param name="cancellationToken">Cancellation token in case the user gets bored</param>
    /// <typeparam name="T">The type of the combination items</typeparam>
    /// <returns>All combinations that meet our standard</returns>
    public static async IAsyncEnumerable<List<T>> GetAllAsync<T>(
        IAsyncEnumerable<T> source, 
        int minElements,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var itemsReadSoFar = new List<T>();

        await foreach (T item in source.WithCancellation(cancellationToken))
        {
            if (item == null)
                continue;

            itemsReadSoFar.Add(item);
            
            foreach (var combo in GenerateNewCombinations(itemsReadSoFar, minElements, cancellationToken))
                yield return combo;
        }
    }

    /// <summary>
    /// Generates new possible combinations from the new item 
    /// </summary>
    /// <param name="itemsReadSoFar">Items read so far</param>
    /// <param name="minElements">Minimum elements needed to yield combinations</param>
    /// <param name="cancellationToken">Cancellation token in case the user gets bored</param>
    /// <typeparam name="T">The type of the combination items</typeparam>
    /// <returns>New combinations made possible by reading the new item</returns>
    private static IEnumerable<List<T>> GenerateNewCombinations<T>(
        IReadOnlyList<T> itemsReadSoFar,
        int minElements,
        CancellationToken cancellationToken)
    {
        int maxIndex = itemsReadSoFar.Count - 1;
        T newItem = itemsReadSoFar[maxIndex];

        return GenerateRecursive([newItem], itemsReadSoFar, maxIndex - 1, minElements, cancellationToken);
    }

    /// <summary>
    /// Finds subsets of combinations recursively by backtracking
    /// </summary>
    /// <param name="currentCombination">The combination under construction</param>
    /// <param name="itemsReadSoFar">All items we've read so far</param>
    /// <param name="ceilingIndex">Current ceiling index. Lowers as we backtrack</param>
    /// <param name="minElements">Minimum elements needed to yield combinations</param>
    /// <param name="cancellationToken">Cancellation token in case the user gets bored</param>
    /// <typeparam name="T">The type of the combination items</typeparam>
    /// <returns>A subset of combinations</returns>
    private static IEnumerable<List<T>> GenerateRecursive<T>(
        List<T> currentCombination, 
        IReadOnlyList<T> itemsReadSoFar, 
        int ceilingIndex, 
        int minElements,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        if (currentCombination.Count >= minElements)
            yield return [.. currentCombination];

        for (int i = ceilingIndex; i >= 0; i--)
        {
            currentCombination.Add(itemsReadSoFar[i]);
            
            foreach (var combo in GenerateRecursive(currentCombination, itemsReadSoFar, i - 1, minElements, cancellationToken))
                yield return combo;
            
            currentCombination.RemoveAt(currentCombination.Count - 1);
        }
    }
}