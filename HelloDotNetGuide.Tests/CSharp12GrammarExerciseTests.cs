using System;
using System.IO;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    public class CSharp12GrammarExerciseTests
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

        // ScenarioId: SCN-dec9f6e7
        

        // ScenarioId: SCN-f430d8c3
        [Fact]
        public void InlineArrays_DefensiveGuards_LoopRunsExactly20Times()
        {
            // The guard is `for (int i = 0; i < 20; i++)` — runs exactly 20 times.
            var output = CaptureConsole(() => CSharp12GrammarExercise.InlineArrays());

            // Split on newlines; each number is on its own line via Console.WriteLine
            var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            // Exactly 20 lines for values 0..19
            Assert.Equal(20, lines.Length);
        }

        // ScenarioId: SCN-a1f54fc8
        [Fact]
        public void OutputPrint_HappyPath_PrintsTupleValues()
        {
            var output = CaptureConsole(() => CSharp12GrammarExercise.OutputPrint());

            // The format is: 输出：Item1={point.Item1}, Item2={point.Item2}
            Assert.Contains("Item1=10", output);
            Assert.Contains("Item2=20", output);
        }

        // ScenarioId: SCN-a41b1315
        [Fact]
        public void DefaultLambdaParameters_HappyPath_DoesNotThrow()
        {
            var exception = Record.Exception(() => CSharp12GrammarExercise.DefaultLambdaParameters());

            Assert.Null(exception);
            // Verify lambda semantics independently
            Func<double, double> cube = x => x * x * x;
            Assert.Equal(8.0, cube(2.0));
            Assert.Equal(27.0, cube(3.0));
        }

        // ScenarioId: SCN-2bcd6b2b
        

        

        [Fact]
        public void Buffer_CanSetAndGetValuesViaIndexer()
        {
            // Use fully-qualified name to avoid ambiguity with System.Buffer
            var buffer = new HelloDotNetGuide.CSharp语法.Buffer();
            buffer[0] = 42;
            buffer[19] = 99;

            Assert.Equal(42, buffer[0]);
            Assert.Equal(99, buffer[19]);
        }

        [Fact]
        public void Distance_MagnitudeAndDirection_ComputedCorrectly()
        {
            var dist = new Distance(3, 4);

            Assert.Equal(5.0, dist.Magnitude, precision: 10);
            Assert.Equal(Math.Atan2(4, 3), dist.Direction, precision: 10);
        }

        [Fact]
        public void Person_NameAndAge_SetFromConstructor()
        {
            var person = new Person("追逐时光者", 30);

            Assert.Equal("追逐时光者", person.Name);
            Assert.Equal(30, person.Age);
        }
    }
}
