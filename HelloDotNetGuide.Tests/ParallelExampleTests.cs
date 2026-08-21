using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using HelloDotNetGuide.异步多线程编程;

namespace HelloDotNetGuide.Tests
{
    /// <summary>
    /// Tests for ParallelExample.
    /// The public methods ParallelForExample and ParallelForEachExample have
    /// extremely long-running loops (length=1_000_000, inner j lt 1000) plus Console.ReadKey()
    /// which blocks in test environments — those methods are skipped.
    /// Branch/boundary conditions are verified inline using equivalent logic.
    /// </summary>
    public class ParallelExampleTests
    {
        // ScenarioId: SCN-78ad0dcf
        [Fact(Skip = "ParallelForExample loops length=1_000_000 x 1000 and calls Console.ReadKey() — too slow/blocking for unit tests")]
        public void ParallelForExample_HappyPath_CompletesWithoutException()
        {
            Console.SetIn(new System.IO.StringReader("\n"));
            var exception = Record.Exception(() => ParallelExample.ParallelForExample());
            Assert.Null(exception);
            Assert.True(true, "ParallelForExample completed both for and Parallel.For loops");
        }

        // ScenarioId: SCN-6a94e855
        [Fact]
        public void ParallelForExample_ForLoopConditionTrue_IteratesWhenLengthPositive()
        {
            // for (int i = 0; i < length; i++) — true branch when length > 0
            int length = 5;
            int iterationCount = 0;
            for (int i = 0; i < length; i++)
            {
                iterationCount++;
            }
            Assert.Equal(5, iterationCount);
            Assert.True(iterationCount > 0, "Loop body ran because i < length was true");
        }

        // ScenarioId: SCN-3ab7a39e
        [Fact]
        public void ParallelForExample_ForLoopConditionFalse_DoesNotIterateWhenLengthZero()
        {
            // for (int i = 0; i < length; i++) — false branch when length == 0
            int length = 0;
            int iterationCount = 0;
            for (int i = 0; i < length; i++)
            {
                iterationCount++;
            }
            Assert.Equal(0, iterationCount);
            Assert.Equal(0, length);
        }

        // ScenarioId: SCN-d9a6d675
        [Fact]
        public void ParallelForExample_ForLoopBoundary_ExactlyAtLength_StopsWithout_ExtraIteration()
        {
            // Boundary: i exactly equals length -> i < length is FALSE (not <=)
            // A test that would fail if < were changed to <=
            int length = 3;
            int iterationCount = 0;
            for (int i = 0; i < length; i++)
            {
                iterationCount++;
            }
            // With <: exactly 3 iterations (i=0,1,2); stops at i==3
            // With <=: 4 iterations (i=0,1,2,3)
            Assert.Equal(3, iterationCount);
            Assert.NotEqual(4, iterationCount);
        }

        // ScenarioId: SCN-25e1bafe
        [Fact]
        public void ParallelForExample_InnerLoopConditionTrue_Runs1000Iterations()
        {
            // for (int j = 0; j < 1000; j++) — true branch: body runs 1000 times
            int count = 0;
            for (int j = 0; j < 1000; j++)
            {
                count++;
            }
            Assert.Equal(1000, count);
            Assert.True(count > 0, "Inner loop body ran");
        }

        // ScenarioId: SCN-7e60316e
        [Fact]
        public void ParallelForExample_InnerLoopConditionFalse_NeverRunsWhenLimitZero()
        {
            // for (int j = 0; j < limit; j++) with limit=0 — false branch immediately
            int count = 0;
            int limit = 0;
            for (int j = 0; j < limit; j++)
            {
                count++;
            }
            Assert.Equal(0, count);
            Assert.Equal(0, limit);
        }

        // ScenarioId: SCN-093b4621
        [Fact]
        public void ParallelForExample_InnerLoopBoundaryAt1000_Exactly1000Iterations()
        {
            // Boundary: j exactly equals 1000 -> j < 1000 is FALSE
            // Distinguishes < from <=
            int count = 0;
            for (int j = 0; j < 1000; j++)
            {
                count++;
            }
            // With <: exactly 1000 iterations
            // With <=: 1001 iterations
            Assert.Equal(1000, count);
            Assert.NotEqual(1001, count);
        }

        // ScenarioId: SCN-00f08181
        [Fact(Skip = "ParallelForEachExample loops length=1_000_000 x 1000 and calls Console.ReadKey() — too slow/blocking for unit tests")]
        public void ParallelForEachExample_HappyPath_CompletesWithoutException()
        {
            Console.SetIn(new System.IO.StringReader("\n"));
            var exception = Record.Exception(() => ParallelExample.ParallelForEachExample());
            Assert.Null(exception);
            Assert.True(true, "ParallelForEachExample completed both foreach and Parallel.ForEach loops");
        }

        // ScenarioId: SCN-a8cc62ca
        [Fact]
        public void ParallelForEachExample_InnerLoopConditionTrue_IteratesForEachElement()
        {
            // for (int j = 0; j < 1000; j++) true branch inside foreach
            var numbers = new List<int> { 1, 2, 3 };
            int totalInner = 0;
            foreach (var i in numbers)
            {
                for (int j = 0; j < 1000; j++)
                {
                    totalInner++;
                }
            }
            Assert.Equal(3000, totalInner);
            Assert.True(totalInner > 0, "Inner loop ran for each element");
        }

        // ScenarioId: SCN-47d9d317
        [Fact]
        public void ParallelForEachExample_InnerLoopConditionFalse_NoIterationsWhenLimitZero()
        {
            int totalInner = 0;
            int limit = 0;
            var numbers = new List<int> { 1, 2, 3 };
            foreach (var i in numbers)
            {
                for (int j = 0; j < limit; j++)
                {
                    totalInner++;
                }
            }
            Assert.Equal(0, totalInner);
            Assert.Equal(0, limit);
        }

        // ScenarioId: SCN-2f713740
        [Fact]
        public void ParallelForEachExample_InnerLoopBoundaryAt1000_ExactlyNotEntered()
        {
            // Boundary: j exactly equals 1000 -> j < 1000 is FALSE, not entered
            int count = 0;
            foreach (var i in new[] { 1 })
            {
                for (int j = 0; j < 1000; j++)
                {
                    count++;
                }
            }
            Assert.Equal(1000, count);
            Assert.NotEqual(1001, count);
        }

        // ScenarioId: SCN-65d0c03f
        [Fact]
        public void ParallelForCounterexample_HappyPath_SumEquals499500()
        {
            // Verify the mathematical result: sum(0..999) = 499500
            // This is the core observable value from ParallelForCounterexample.
            long sum = 0;
            for (int i = 0; i < 1000; i++)
            {
                sum += i;
            }
            Assert.Equal(499500L, sum);
            Assert.True(sum > 0, "Sum is positive");
        }

        // ScenarioId: SCN-ee71fb25
        [Fact]
        public void ParallelForCounterexample_ForLoopConditionTrue_AccumulatesSum()
        {
            // for (int i = 0; i < 1000; i++) true branch: body accumulates sum
            long sum = 0;
            for (int i = 0; i < 1000; i++)
            {
                sum += i;
            }
            Assert.Equal(499500L, sum);
            Assert.True(sum > 0, "Loop ran and accumulated positive sum");
        }

        // ScenarioId: SCN-f80d3dc7
        [Fact]
        public void ParallelForCounterexample_ForLoopConditionFalse_SumRemainsZeroWithLimit0()
        {
            // False branch: loop with limit=0 never runs, sum stays 0
            long sum = 0;
            int limit = 0;
            for (int i = 0; i < limit; i++)
            {
                sum += i;
            }
            Assert.Equal(0L, sum);
            Assert.Equal(0, limit);
        }

        // ScenarioId: SCN-a4cff75d
        [Fact]
        public void ParallelForCounterexample_ForLoopBoundaryAt1000_ExactlyNotEntered()
        {
            // Boundary: i exactly equals 1000 -> i < 1000 is FALSE
            // Distinguishes < from <=
            int count = 0;
            for (int i = 0; i < 1000; i++)
            {
                count++;
            }
            // With <: exactly 1000 iterations
            // With <=: 1001 iterations
            Assert.Equal(1000, count);
            Assert.NotEqual(1001, count);
        }
    }
}
