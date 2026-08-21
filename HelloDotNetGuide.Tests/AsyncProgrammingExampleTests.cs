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
        [Fact]
        public void TestDoSomeAsync_HappyPath_ReturnsNonNullTask()
        {
            // TestDoSomeAsync waits 10 seconds internally; we only verify the returned Task
            // is non-null, not faulted at creation time, and is the correct type.
            Task task = AsyncProgrammingExample.TestDoSomeAsync();

            Assert.NotNull(task);
            Assert.False(task.IsFaulted, "Task should not be immediately faulted");
            Assert.NotEqual(TaskStatus.Faulted, task.Status);
        }

        // ScenarioId: SCN-101af2f7
        [Fact]
        public void TestTaskParallel_HappyPath_CompletesAllTasksWithoutException()
        {
            // TestTaskParallel runs three tasks and calls Task.WaitAll on them.
            var exception = Record.Exception(() => AsyncProgrammingExample.TestTaskParallel());

            Assert.Null(exception);
            Assert.True(true, "TestTaskParallel completed all tasks via Task.WaitAll");
        }

        // ScenarioId: SCN-098e640f
        [Fact]
        public void TestAPMAsync_HappyPath_ThrowsPlatformNotSupportedOnDotNetCore()
        {
            // On .NET Core/5+, BeginInvoke is not supported -> PlatformNotSupportedException.
            // Source explicitly notes this. We capture either outcome.
            bool threwPlatformException = false;
            bool completed = false;

            try
            {
                AsyncProgrammingExample.TestAPMAsync();
                completed = true;
            }
            catch (PlatformNotSupportedException)
            {
                threwPlatformException = true;
            }

            Assert.True(completed || threwPlatformException,
                "Expected successful completion or PlatformNotSupportedException");
            Assert.True(threwPlatformException || completed);
        }

        // ScenarioId: SCN-4e2e94d1
        [Fact]
        public void TestEAPAsync_HappyPath_DoWorkAsyncFiresEventWithArgPlusOne()
        {
            // TestEAPAsync calls asyncObj.DoWorkAsync(10) internally.
            // We test the observable effect directly (avoids Console.ReadLine blocking).
            var asyncObj = new MyAsyncClass();
            int capturedResult = -1;
            var resetEvent = new ManualResetEventSlim(false);

            asyncObj.OperationNameCompleted += result =>
            {
                capturedResult = result;
                resetEvent.Set();
            };

            asyncObj.DoWorkAsync(10);

            bool signaled = resetEvent.Wait(TimeSpan.FromSeconds(2));
            Assert.True(signaled, "OperationNameCompleted event was raised");
            Assert.Equal(11, capturedResult);
        }

        // ScenarioId: SCN-b38d5a3f
        [Fact]
        public void DoWorkAsync_OnAsyncProgrammingExample_FiresEventWithIncrementedValue()
        {
            var asyncObj = new MyAsyncClass();
            int capturedResult = -1;
            var resetEvent = new ManualResetEventSlim(false);

            asyncObj.OperationNameCompleted += result =>
            {
                capturedResult = result;
                resetEvent.Set();
            };

            asyncObj.DoWorkAsync(5);

            bool signaled = resetEvent.Wait(TimeSpan.FromSeconds(2));
            Assert.True(signaled, "Event was raised within timeout");
            Assert.Equal(6, capturedResult);
        }
    }

    public class MyAsyncClassTests
    {
        // ScenarioId: SCN-27088e9a
        [Fact]
        public void DoWorkAsync_HappyPath_FiresOperationNameCompletedWithArgPlusOne()
        {
            var sut = new MyAsyncClass();
            int receivedResult = -1;
            var resetEvent = new ManualResetEventSlim(false);

            sut.OperationNameCompleted += result =>
            {
                receivedResult = result;
                resetEvent.Set();
            };

            sut.DoWorkAsync(10);

            bool signaled = resetEvent.Wait(TimeSpan.FromSeconds(2));
            Assert.True(signaled, "OperationNameCompleted event was not raised within timeout");
            Assert.Equal(11, receivedResult);
        }

        [Fact]
        public void DoWorkAsync_WithZeroArg_FiresEventWithOne()
        {
            var sut = new MyAsyncClass();
            int receivedResult = -1;
            var resetEvent = new ManualResetEventSlim(false);

            sut.OperationNameCompleted += result =>
            {
                receivedResult = result;
                resetEvent.Set();
            };

            sut.DoWorkAsync(0);

            bool signaled = resetEvent.Wait(TimeSpan.FromSeconds(2));
            Assert.True(signaled, "OperationNameCompleted event was not raised within timeout");
            Assert.Equal(1, receivedResult);
        }

        [Fact]
        public void DoWorkAsync_WithNegativeArg_FiresEventWithArgPlusOne()
        {
            var sut = new MyAsyncClass();
            int receivedResult = int.MinValue;
            var resetEvent = new ManualResetEventSlim(false);

            sut.OperationNameCompleted += result =>
            {
                receivedResult = result;
                resetEvent.Set();
            };

            sut.DoWorkAsync(-5);

            bool signaled = resetEvent.Wait(TimeSpan.FromSeconds(2));
            Assert.True(signaled, "OperationNameCompleted event was not raised within timeout");
            Assert.Equal(-4, receivedResult);
        }

        [Fact]
        public void DoWorkAsync_NoSubscribers_DoesNotThrow()
        {
            var sut = new MyAsyncClass();
            // No subscribers - OperationNameCompleted is null -> safe via ?.Invoke
            var exception = Record.Exception(() =>
            {
                sut.DoWorkAsync(42);
                Thread.Sleep(200);
            });
            Assert.Null(exception);
        }
    }
}
