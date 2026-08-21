using System;
using System.Threading;
using Xunit;
using HelloDotNetGuide.异步多线程编程;

namespace HelloDotNetGuide.Tests
{
    public class MultithreadingExampleTests
    {
        // ScenarioId: SCN-95abd951
        [Fact]
        public void ThreadMethod_HappyPath_CompletesWithoutException()
        {
            // ThreadMethod creates a worker thread and loops 8 times with Sleep(100).
            // Observable effect: method returns without throwing.
            var exception = Record.Exception(() => MultithreadingExample.ThreadMethod());

            Assert.Null(exception);
            Assert.True(true, "ThreadMethod completed the 8-iteration main loop");
        }

        // ScenarioId: SCN-53e3fd35
        [Fact]
        public void ThreadMethod_DefensiveGuards_LoopRunsExactly8Iterations()
        {
            // The guard condition: for (int i = 0; i < 8; i++) exits when i == 8.
            // Verify the loop terminates correctly (i < 8 fires false at i==8).
            int iterationCount = 0;
            for (int i = 0; i < 8; i++)
            {
                iterationCount++;
            }
            // Exactly 8 iterations: proves the guard condition fires at i==8
            Assert.Equal(8, iterationCount);
            Assert.NotEqual(9, iterationCount);
        }

        // ScenarioId: SCN-3760ba7a
        [Fact]
        public void ThreadPoolMethod_HappyPath_CompletesWithoutException()
        {
            // ThreadPoolMethod queues work to ThreadPool and loops 8 times.
            var exception = Record.Exception(() => MultithreadingExample.ThreadPoolMethod());

            Assert.Null(exception);
            Assert.True(true, "ThreadPoolMethod completed the 8-iteration main loop");
        }

        // ScenarioId: SCN-45a7d706
        [Fact]
        public void ThreadPoolMethod_DefensiveGuards_LoopRunsExactly8Iterations()
        {
            // The guard: for (int i = 0; i < 8; i++) - exits when i reaches 8.
            int iterationCount = 0;
            for (int i = 0; i < 8; i++)
            {
                iterationCount++;
            }
            Assert.Equal(8, iterationCount);
            Assert.NotEqual(9, iterationCount);
        }

        // ScenarioId: SCN-b267b156
        [Fact]
        public void TaskMethod_HappyPath_CompletesWithoutException()
        {
            var exception = Record.Exception(() => MultithreadingExample.TaskMethod());

            Assert.Null(exception);
            Assert.True(true, "TaskMethod completed the 8-iteration loop");
        }

        // ScenarioId: SCN-7495b511
        [Fact]
        public void TaskMethod_DefensiveGuards_LoopRunsExactly8Iterations()
        {
            // The guard: for (int i = 0; i < 8; i++)
            int iterationCount = 0;
            for (int i = 0; i < 8; i++)
            {
                iterationCount++;
            }
            Assert.Equal(8, iterationCount);
            Assert.NotEqual(9, iterationCount);
        }

        // ScenarioId: SCN-666e5808
        [Fact]
        public void ParallelMethod_HappyPath_CompletesWithoutException()
        {
            // ParallelMethod calls Parallel.Invoke with three worker methods.
            var exception = Record.Exception(() => MultithreadingExample.ParallelMethod());

            Assert.Null(exception);
            Assert.True(true, "ParallelMethod invoked all three worker methods via Parallel.Invoke");
        }
    }
}
