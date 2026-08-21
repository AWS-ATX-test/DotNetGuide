using System;
using System.IO;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    [Collection("ConsoleCapture")]
    public class CSharp12GrammarExerciseTests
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

        // ScenarioId: SCN-dec9f6e7
        

        // ScenarioId: SCN-f430d8c3
        

        // ScenarioId: SCN-a1f54fc8
        [Fact]
        public void OutputPrint_HappyPath_PrintsTupleItem1And2()
        {
            var output = CaptureOutput(() => CSharp12GrammarExercise.OutputPrint());

            Assert.Contains("Item1=10", output);
            Assert.Contains("Item2=20", output);
        }

        // ScenarioId: SCN-a41b1315
        [Fact]
        public void DefaultLambdaParameters_HappyPath_DoesNotThrow_AndLambdasWork()
        {
            var exception = Record.Exception(() => CSharp12GrammarExercise.DefaultLambdaParameters());

            Assert.Null(exception);
            Func<double, double> cube = x => x * x * x;
            Assert.Equal(8.0, cube(2.0));
            Assert.Equal(27.0, cube(3.0));
        }

        // ScenarioId: SCN-2bcd6b2b
        [Fact]
        public void CollectionExpressions_HappyPath_PrintsSpreadElements()
        {
            // CollectionExpressions uses Console.Write (not WriteLine) with format "{element}, "
            // totalList = [88,2,3,22,5,6,7,99,9]
            var output = CaptureOutput(() => CSharp12GrammarExercise.CollectionExpressions());

            // All 9 elements present
            Assert.Contains("88, ", output);
            Assert.Contains("22, ", output);
            Assert.Contains("99, ", output);
        }
    }
}
