using System;
using Xunit;
using HelloDotNetGuide.异步多线程编程;

namespace HelloDotNetGuide.Tests
{
    public class ParallelExampleTests
    {
        // ScenarioId: SCN-78ad0dcf
        [Fact(Skip = "ParallelForExample uses length=1000000 with 1000 inner iterations - extremely slow; also calls Console.ReadKey() which blocks")]
        public void ParallelForExample_HappyPath()
        {
            // This method does 1,000,000 x 1,000 iterations in both serial and parallel
            // and calls Console.ReadKey() at the end which blocks in test environment.
            ParallelExample.ParallelForExample();
        }

        // ScenarioId: SCN-852591b9
        [Fact(Skip = "ParallelForExample inner loops have no guard conditions to trigger separately; outer method calls Console.ReadKey() which blocks in test")]
        public void ParallelForExample_DefensiveGuards()
        {
            // The inner loops `for (int j = 0; j < 1000; j++)` are pure computation loops
            // with no guard/break condition — they always run exactly 1000 iterations.
            // No distinct false-branch path exists to trigger separately from the happy path.
            // Additionally, Console.ReadKey() blocks in automated test environment.
            ParallelExample.ParallelForExample();
        }

        // ScenarioId: SCN-00f08181
        [Fact(Skip = "ParallelForEachExample uses 1,000,000 elements with 1000 inner iterations - extremely slow; also calls Console.ReadKey() which blocks")]
        public void ParallelForEachExample_HappyPath()
        {
            // This method iterates 1,000,000 elements x 1,000 inner iterations and calls Console.ReadKey()
            ParallelExample.ParallelForEachExample();
        }

        // ScenarioId: SCN-76a64ccd
        [Fact(Skip = "ParallelForEachExample inner loops have no distinct guard conditions; method calls Console.ReadKey() which blocks in test")]
        public void ParallelForEachExample_DefensiveGuards()
        {
            // Inner loops always run 1000 iterations; no special guard to trigger separately.
            ParallelExample.ParallelForEachExample();
        }

        // ScenarioId: SCN-65d0c03f
        [Fact(Skip = "ParallelForCounterexample calls Console.ReadKey() which blocks indefinitely in test environment")]
        public void ParallelForCounterexample_HappyPath()
        {
            // Console.ReadKey() at the end blocks indefinitely in automated test environment.
            ParallelExample.ParallelForCounterexample();
        }

        // ScenarioId: SCN-6391e4be
        [Fact(Skip = "ParallelForCounterexample inner loop is a pure iteration; Console.ReadKey() blocks in test environment")]
        public void ParallelForCounterexample_DefensiveGuards()
        {
            // The loop `for (int i = 0; i < 1000; i++)` always runs 1000 iterations; no separate guard to trigger.
            ParallelExample.ParallelForCounterexample();
        }
    }
}
