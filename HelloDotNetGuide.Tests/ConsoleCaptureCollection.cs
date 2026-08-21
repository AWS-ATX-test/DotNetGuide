using Xunit;

namespace HelloDotNetGuide.Tests
{
    /// <summary>
    /// All tests that capture Console.Out are placed in this collection
    /// so xUnit runs them sequentially (no parallel Console.SetOut interference).
    /// </summary>
    [CollectionDefinition("ConsoleCapture")]
    public class ConsoleCaptureCollection : ICollectionFixture<object>
    {
    }
}
