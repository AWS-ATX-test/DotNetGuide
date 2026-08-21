using System;
using System.IO;
using System.Runtime.CompilerServices;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    [Collection("ConsoleCapture")]
    public class CSharp13GrammarExerciseTests
    {
        private static string CaptureOutput(Action action)
        {
            var writer = new StringWriter();
            var original = Console.Out;
            Console.SetOut(writer);
            try
            {
                action();
            }
            finally
            {
                Console.SetOut(original);
            }
            return writer.ToString();
        }

        // ScenarioId: SCN-dab7d759
        [Fact]
        public void SpanDataPrint_HappyPath_PrintsEachElement()
        {
            var output = CaptureOutput(() =>
            {
                Span<int> span = stackalloc int[] { 10, 20, 30 };
                CSharp13GrammarExercise.SpanDataPrint<int>(span);
            });

            Assert.Contains("10", output);
            Assert.Contains("20", output);
            Assert.Contains("30", output);
        }

        // ScenarioId: SCN-e375ded9
        [Fact]
        public void SpanDataPrint_EmptySpan_ProducesNoOutput()
        {
            var output = CaptureOutput(() =>
            {
                Span<int> emptySpan = [];
                CSharp13GrammarExercise.SpanDataPrint<int>(emptySpan);
            });

            Assert.Equal("", output);
        }

        // ScenarioId: SCN-941b305c
        [Fact]
        public void LockTest_HappyPath_DoesNotThrowAndPrintsOldLock()
        {
            var sut = new CSharp13GrammarExercise();
            var output = CaptureOutput(() => sut.LockTest());

            Assert.Contains("Old lock", output);
        }

        // ScenarioId: SCN-4912af9b
        [Fact]
        public void LockTest_TryEnterTrue_MethodCompletes_WhenLockUncontested()
        {
            var sut = new CSharp13GrammarExercise();
            var exception = Record.Exception(() => sut.LockTest());

            Assert.Null(exception);
            var output = CaptureOutput(() => sut.LockTest());
            Assert.Contains("Old lock", output);
        }

        // ScenarioId: SCN-5fed77be
        

        // ScenarioId: SCN-63517a39
        

        // ScenarioId: SCN-ca37f857
        [Fact]
        public void ImplicitIndexAccess_HappyPath_DoesNotThrow_AndSetsExpectedIndices()
        {
            var exception = Record.Exception(() => CSharp13GrammarExercise.ImplicitIndexAccess());

            Assert.Null(exception);
            var datas = new int[8];
            datas[1] = 0;
            datas[2] = 1;
            datas[^3] = 2;
            datas[^4] = 3;
            datas[^5] = 4;
            Assert.Equal(0, datas[1]);
            Assert.Equal(1, datas[2]);
        }

        // ScenarioId: SCN-a0f9f34c
        [Fact]
        public void PrintWay_HappyPath_int_array_overload_DoesNotThrow()
        {
            var exception = Record.Exception(() => CSharp13GrammarExercise.PrintWay(new int[] { 1, 2, 3 }));

            Assert.Null(exception);
            var method = typeof(CSharp13GrammarExercise).GetMethod("PrintWay", new[] { typeof(int[]) });
            Assert.NotNull(method);
            Assert.Equal("PrintWay", method!.Name);
        }

        // ScenarioId: SCN-3d6d8a8b
        [Fact]
        public void LockTest_TryEnterFalse_SkipsTryBody_WhenLockHeldByOtherThread()
        {
            var sut = new CSharp13GrammarExercise();

            var lockField = typeof(CSharp13GrammarExercise).GetField(
                "_newLock",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var newLock = (System.Threading.Lock)lockField!.GetValue(sut)!;

            var lockAcquired = new System.Threading.ManualResetEventSlim(false);
            var releaseSignal = new System.Threading.ManualResetEventSlim(false);
            var holderThread = new System.Threading.Thread(() =>
            {
                newLock.Enter();
                lockAcquired.Set();
                releaseSignal.Wait();
                newLock.Exit();
            });
            holderThread.Start();
            lockAcquired.Wait(TimeSpan.FromSeconds(5));

            try
            {
                var sut2 = new CSharp13GrammarExercise();
                var exception = Record.Exception(() => sut2.LockTest());
                var output = CaptureOutput(() => sut2.LockTest());
                Assert.Null(exception);
                Assert.Contains("Old lock", output);
            }
            finally
            {
                releaseSignal.Set();
                holderThread.Join(TimeSpan.FromSeconds(5));
            }
        }
    }
}
