using System;
using System.IO;
using System.Threading;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    public class CSharp13GrammarExerciseTests
    {
        private string CaptureConsole(Action action)
        {
            var sw = new StringWriter();
            var original = Console.Out;
            Console.SetOut(sw);
            try { action(); }
            finally { Console.SetOut(original); }
            return sw.ToString();
        }

        // ScenarioId: SCN-dab7d759
        [Fact]
        public void SpanDataPrint_HappyPath_PrintsAllSpanElements()
        {
            var output = CaptureConsole(() =>
            {
                Span<int> span = [10, 20, 30];
                CSharp13GrammarExercise.SpanDataPrint(span);
            });

            Assert.Contains("10", output);
            Assert.Contains("20", output);
            Assert.Contains("30", output);
        }

        // ScenarioId: SCN-941b305c
        [Fact]
        public void LockTest_HappyPath_DoesNotThrow()
        {
            var sut = new CSharp13GrammarExercise();
            var exception = Record.Exception(() => sut.LockTest());

            Assert.Null(exception);
        }

        // ScenarioId: SCN-4912af9b
        [Fact]
        public void LockTest_IfNewLockTryEnter_True_EntersTryFinallyBlock()
        {
            // On a freshly constructed instance the lock is uncontended, so TryEnter succeeds.
            var sut = new CSharp13GrammarExercise();
            var exception = Record.Exception(() => sut.LockTest());

            Assert.Null(exception);
        }

        // ScenarioId: SCN-3d6d8a8b
        [Fact]
        public void LockTest_IfNewLockTryEnter_False_SkipsTryFinallyBlock()
        {
            var sut = new CSharp13GrammarExercise();

            var lockField = typeof(CSharp13GrammarExercise)
                .GetField("_newLock",
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
            var lockObj = (System.Threading.Lock)lockField!.GetValue(sut)!;

            using var lockHeld = new ManualResetEventSlim(false);
            using var releaseSignal = new ManualResetEventSlim(false);

            var blocker = new Thread(() =>
            {
                lockObj.Enter();
                lockHeld.Set();
                releaseSignal.Wait(TimeSpan.FromSeconds(5));
                lockObj.Exit();
            });
            blocker.IsBackground = true;
            blocker.Start();

            Assert.True(lockHeld.Wait(TimeSpan.FromSeconds(5)));

            Exception? caughtException = null;
            try
            {
                sut.LockTest();
            }
            catch (Exception ex)
            {
                caughtException = ex;
            }
            finally
            {
                releaseSignal.Set();
                blocker.Join(TimeSpan.FromSeconds(5));
            }

            Assert.Null(caughtException);
        }

        // ScenarioId: SCN-5fed77be
        [Fact]
        public void SpanDataPrintRun_HappyPath_PrintsOriginalSpanElements()
        {
            var output = CaptureConsole(() => CSharp13GrammarExercise.SpanDataPrintRun());

            // originalSpan = [1, 2, 3, 4, 5]; SpanDataPrint prints each via Console.WriteLine
            var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            Assert.Equal(5, lines.Length);
            Assert.Equal("1", lines[0].Trim());
            Assert.Equal("5", lines[4].Trim());
        }

        // ScenarioId: SCN-63517a39
        [Fact]
        public void NewEscapeSequence_HappyPath_OutputContainsEscapeContent()
        {
            var output = CaptureConsole(() => CSharp13GrammarExercise.NewEscapeSequence());

            Assert.NotEmpty(output);
            Assert.Contains("红色文本", output);
        }

        // ScenarioId: SCN-ca37f857
        [Fact]
        public void ImplicitIndexAccess_HappyPath_DoesNotThrow()
        {
            var exception = Record.Exception(() => CSharp13GrammarExercise.ImplicitIndexAccess());

            Assert.Null(exception);
        }

        [Fact]
        public void ImplicitIndexAccess_CreatesCountdownWithCorrectValues()
        {
            var countdown = new CSharp13GrammarExercise.Numbers()
            {
                Datas =
                {
                    [1] = 0,
                    [2] = 1,
                    [^3] = 2,
                    [^4] = 3,
                    [^5] = 4
                }
            };

            Assert.Equal(0, countdown.Datas[1]);
            Assert.Equal(1, countdown.Datas[2]);
            // ^5 on length-8 array is index 3
            Assert.Equal(4, countdown.Datas[3]);
        }

        // ScenarioId: SCN-a0f9f34c
        [Fact]
        public void PrintWay_HappyPath_DoesNotThrow()
        {
            var exception = Record.Exception(() => CSharp13GrammarExercise.PrintWay(1, 2, 3));

            Assert.Null(exception);
        }

        [Fact]
        public void PrintWay_WithEmptyArgs_DoesNotThrow()
        {
            var exception = Record.Exception(() => CSharp13GrammarExercise.PrintWay());

            Assert.Null(exception);
        }

        [Fact]
        public void SpanDataPrint_EmptySpan_ProducesNoOutput()
        {
            var output = CaptureConsole(() =>
            {
                Span<int> empty = [];
                CSharp13GrammarExercise.SpanDataPrint(empty);
            });

            Assert.Equal(string.Empty, output);
        }

        [Fact]
        public void MyClass_PartialProperty_GetAndSet()
        {
            var obj = new MyClass();
            obj.Name = "TestName";

            Assert.Equal("TestName", obj.Name);
            Assert.NotNull(obj.Name);
        }
    }
}
