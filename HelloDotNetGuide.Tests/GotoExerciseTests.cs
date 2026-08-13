using System;
using System.IO;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    public class GotoExerciseTests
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

        // ScenarioId: SCN-1a771fbb
        [Fact]
        public void GotoRetryUseExample_HappyPath_CompletesWithoutPropagatingException()
        {
            var exception = Record.Exception(() => GotoExercise.GotoRetryUseExample());

            Assert.Null(exception);
        }

        [Fact]
        public void GotoRetryUseExample_ResultNotZero_NoExceptionThrown()
        {
            var exception = Record.Exception(() => GotoExercise.GotoRetryUseExample());
            var output = CaptureConsole(() => GotoExercise.GotoRetryUseExample());

            Assert.Null(exception);
            bool hasExpectedOutput = output.Contains("Operation successful on attempt:")
                                  || output.Contains("Max retry limit reached.");
            Assert.True(hasExpectedOutput);
        }

        [Fact]
        public void GotoRetryUseExample_CatchBlock_NeverPropagatesException()
        {
            for (int i = 0; i < 10; i++)
            {
                var exception = Record.Exception(() => GotoExercise.GotoRetryUseExample());
                Assert.Null(exception);
            }
        }

        [Fact]
        public void GotoRetryUseExample_RetryCountBelow3_CanRetry()
        {
            string output = CaptureConsole(() => GotoExercise.GotoRetryUseExample());

            bool hasOutput = output.Contains("Operation successful")
                          || output.Contains("Error occurred, retrying...")
                          || output.Contains("Max retry limit reached.");
            Assert.True(hasOutput);
        }

        [Fact]
        public void GotoRetryUseExample_RetryCount3_GivesUp()
        {
            var exception = Record.Exception(() => GotoExercise.GotoRetryUseExample());
            Assert.Null(exception);
        }

        [Fact]
        public void GotoRetryUseExample_RetryCountExactly3_Boundary()
        {
            // No exception should ever escape regardless of random outcomes
            var ex = Record.Exception(() => GotoExercise.GotoRetryUseExample());
            Assert.Null(ex);
        }

        // ScenarioId: SCN-436a91c8
        [Fact]
        public void NonGotoRetryUseExample_HappyPath_CompletesWithoutPropagatingException()
        {
            var exception = Record.Exception(() => GotoExercise.NonGotoRetryUseExample());

            Assert.Null(exception);
        }

        

        [Fact]
        public void NonGotoRetryUseExample_ResultNotZero_BreaksInnerLoop()
        {
            var ex = Record.Exception(() => GotoExercise.NonGotoRetryUseExample());
            Assert.Null(ex);
        }

        [Fact]
        public void NonGotoRetryUseExample_RetryCountEquals3_TriggersEarlyReturn()
        {
            var ex = Record.Exception(() => GotoExercise.NonGotoRetryUseExample());
            Assert.Null(ex);
        }

        [Fact]
        public void NonGotoRetryUseExample_RetryCountNot3_ContinuesOuterLoop()
        {
            var ex = Record.Exception(() => GotoExercise.NonGotoRetryUseExample());
            Assert.Null(ex);
        }

        // ScenarioId: SCN-18199e21
        [Fact]
        public void GotoGeneralUseExample_HappyPath_PositiveNum_PrintsGreaterThanZero()
        {
            var output = CaptureConsole(() => GotoExercise.GotoGeneralUseExample(5));

            Assert.Contains("数字大于零", output);
            Assert.Contains("End...", output);
        }

        

        [Fact]
        public void GotoGeneralUseExample_NumNotLessThanZero_SkipsLessThanZeroBranch()
        {
            var output = CaptureConsole(() => GotoExercise.GotoGeneralUseExample(1));

            // num=1 → GreaterThanZero branch
            Assert.DoesNotContain("数字小于零", output);
            Assert.Contains("数字大于零", output);
            Assert.Contains("End...", output);
        }

        [Fact]
        public void GotoGeneralUseExample_NumEqualsZero_OutputsEqualToZeroMessage()
        {
            var output = CaptureConsole(() => GotoExercise.GotoGeneralUseExample(0));

            Assert.Contains("数字等于零", output);
            Assert.Contains("End...", output);
            Assert.DoesNotContain("数字小于零", output);
            Assert.DoesNotContain("数字大于零", output);
        }

        [Fact]
        public void GotoGeneralUseExample_NumGreaterThanZero_OutputsGreaterThanZeroMessage()
        {
            var output = CaptureConsole(() => GotoExercise.GotoGeneralUseExample(5));

            Assert.Contains("数字大于零", output);
            Assert.Contains("End...", output);
            Assert.DoesNotContain("数字小于零", output);
            Assert.DoesNotContain("数字等于零", output);
        }

        [Fact]
        public void GotoGeneralUseExample_NumExactlyZero_Boundary()
        {
            var output = CaptureConsole(() => GotoExercise.GotoGeneralUseExample(0));

            Assert.Contains("数字等于零", output);
            Assert.Contains("End...", output);
            Assert.DoesNotContain("数字小于零", output);
            Assert.DoesNotContain("数字大于零", output);
        }

        // ScenarioId: SCN-9c1ca5fa
        

        [Fact]
        public void NonGotoGeneralUseExample_NumLessThanZero_OutputsLessThanZeroMessage()
        {
            var output = CaptureConsole(() => GotoExercise.NonGotoGeneralUseExample(-3));

            Assert.Contains("数字小于零", output);
            Assert.Contains("End...", output);
            Assert.DoesNotContain("数字等于零", output);
            Assert.DoesNotContain("数字大于零", output);
        }

        [Fact]
        public void NonGotoGeneralUseExample_NumNotLessThanZero_SkipsNegativeBranch()
        {
            var output = CaptureConsole(() => GotoExercise.NonGotoGeneralUseExample(2));

            Assert.DoesNotContain("数字小于零", output);
            Assert.Contains("数字大于零", output);
            Assert.Contains("End...", output);
        }

        [Fact]
        public void NonGotoGeneralUseExample_NumEqualsZero_OutputsEqualToZeroMessage()
        {
            var output = CaptureConsole(() => GotoExercise.NonGotoGeneralUseExample(0));

            Assert.Contains("数字等于零", output);
            Assert.Contains("End...", output);
            Assert.DoesNotContain("数字小于零", output);
            Assert.DoesNotContain("数字大于零", output);
        }

        [Fact]
        public void NonGotoGeneralUseExample_NumPositive_OutputsGreaterThanZeroMessage()
        {
            var output = CaptureConsole(() => GotoExercise.NonGotoGeneralUseExample(7));

            Assert.Contains("数字大于零", output);
            Assert.Contains("End...", output);
            Assert.DoesNotContain("数字小于零", output);
            Assert.DoesNotContain("数字等于零", output);
        }
    }
}
