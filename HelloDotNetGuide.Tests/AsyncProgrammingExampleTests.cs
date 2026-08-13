using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using HelloDotNetGuide.异步多线程编程;

namespace HelloDotNetGuide.Tests
{
    public class AsyncProgrammingExampleTests
    {
        // ScenarioId: SCN-b9daee21
        [Fact(Skip = "TestDoSomeAsync uses Task.Delay(10s) - too slow for unit tests; observable effect is Console output only")]
        public async Task TestDoSomeAsync_HappyPath()
        {
            // This method waits 10 seconds and writes to Console.
            // It is a void-return async with no observable return value beyond Console output.
            // Skipped due to 10-second delay making it unsuitable for automated unit testing.
            await AsyncProgrammingExample.TestDoSomeAsync();
        }

        // ScenarioId: SCN-101af2f7
        [Fact]
        public void TestTaskParallel_HappyPath()
        {
            // TestTaskParallel creates and waits for tasks that write to Console.
            // The method completes without exception.
            var exception = Record.Exception(() => AsyncProgrammingExample.TestTaskParallel());
            Assert.Null(exception);
            // Verify no side-effect exceptions were thrown, and the method returned normally
            // The output goes to Console; the only observable behavior is successful completion.
            Assert.True(true, "TestTaskParallel completed without exception");
        }

        // ScenarioId: SCN-098e640f
        [Fact(Skip = "TestAPMAsync calls Console.ReadLine() which blocks indefinitely in test environment; BeginInvoke is not supported on .NET Core+")]
        public void TestAPMAsync_HappyPath()
        {
            // APM BeginInvoke is not supported in .NET Core/.NET 5+
            // This method also calls Console.ReadLine() which blocks in test.
            AsyncProgrammingExample.TestAPMAsync();
        }

        // ScenarioId: SCN-4e2e94d1
        [Fact(Skip = "TestEAPAsync calls Console.ReadLine() which blocks indefinitely in test environment")]
        public void TestEAPAsync_HappyPath()
        {
            // This method calls Console.ReadLine() which blocks indefinitely in a test.
            AsyncProgrammingExample.TestEAPAsync();
        }
    }

    public class MyAsyncClassTests
    {
        // ScenarioId: SCN-27088e9a
        [Fact]
        public void DoWorkAsync_HappyPath_FiresOperationNameCompletedWithArgPlusOne()
        {
            // Arrange
            var sut = new MyAsyncClass();
            int capturedResult = -1;
            var completionEvent = new ManualResetEventSlim(false);

            sut.OperationNameCompleted += result =>
            {
                capturedResult = result;
                completionEvent.Set();
            };

            // Act
            sut.DoWorkAsync(10);

            // Wait for async thread pool work to complete (max 5 seconds)
            bool completed = completionEvent.Wait(TimeSpan.FromSeconds(5));

            // Assert
            Assert.True(completed, "DoWorkAsync did not complete within timeout");
            Assert.Equal(11, capturedResult); // arg + 1 = 10 + 1 = 11
        }

        [Fact]
        public void DoWorkAsync_WithZeroArg_FiresEventWithOne()
        {
            // Arrange
            var sut = new MyAsyncClass();
            int capturedResult = -1;
            var completionEvent = new ManualResetEventSlim(false);

            sut.OperationNameCompleted += result =>
            {
                capturedResult = result;
                completionEvent.Set();
            };

            // Act
            sut.DoWorkAsync(0);
            bool completed = completionEvent.Wait(TimeSpan.FromSeconds(5));

            // Assert
            Assert.True(completed, "DoWorkAsync did not complete within timeout");
            Assert.Equal(1, capturedResult); // 0 + 1 = 1
        }

        [Fact]
        public void DoWorkAsync_WithNoSubscriber_DoesNotThrow()
        {
            // When no subscriber, OperationNameCompleted is null, so Invoke is skipped
            var sut = new MyAsyncClass();
            var exception = Record.Exception(() =>
            {
                sut.DoWorkAsync(5);
                Thread.Sleep(200); // let thread pool work complete
            });

            Assert.Null(exception);
            // No exception means the null-check on OperationNameCompleted worked correctly
            Assert.IsType<MyAsyncClass>(sut);
        }
    }
}
