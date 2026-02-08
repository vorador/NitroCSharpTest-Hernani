namespace NitroCSharpTest.Tests;

public static class HappyCombinationData
{
    public static IEnumerable<TestCaseData> SuccessCases
    {
        get
        {
            yield return new TestCaseData(
                (string[])["A", "B", "C"],
                2,
                4,
                (string[][])
                [
                    ["A", "B"],
                    ["A", "C"],
                    ["B", "C"],
                    ["A", "B", "C"]
                ]
            ).SetName("ThreeStringsWithTwoMinElementsReturnsFourCombo");

            yield return new TestCaseData(
                (string[])["A", "B", "C"],
                1,
                7,
                (string[][])
                [
                    ["A"],
                    ["B"],
                    ["C"],
                    ["A", "B"],
                    ["A", "C"],
                    ["B", "C"],
                    ["A", "B", "C"]
                ]
            ).SetName("ThreeStringsWithOneMinElementsReturnsSevenCombo");

            yield return new TestCaseData(
                (string[])["Solo"],
                1,
                1,
                (string[][])[["Solo"]]
            ).SetName("OneStringWithOneMinElementsReturnsOneCombo");
        }
    }
}