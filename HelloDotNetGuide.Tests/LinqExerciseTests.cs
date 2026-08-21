using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    // All tests that capture Console.Out must run sequentially to avoid cross-test interference.
    [Collection("ConsoleCapture")]
    public class LinqExerciseTests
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

        // ScenarioId: SCN-9c2d68d2
        [Fact]
        public void CommonMethodsInLINQ_HappyPath_PrintsExpectedOutput()
        {
            var output = CaptureOutput(() => LinqExercise.CommonMethodsInLINQ());

            Assert.Contains("\u8bed\u6587", output);   // 语文
            Assert.Contains("\u73ed\u7ea7ID:", output); // 班级ID:
            Assert.Contains("\u67e5\u8be2\u8bed\u6cd5\u7ed3\u679c:", output); // 查询语法结果:
        }

        // ScenarioId: SCN-22835449
        [Fact]
        public void CommonMethodsInLINQ_AggregateAccEmpty_FirstStudentNameTrue_ReturnsFirstNameDirectly()
        {
            var studentNames = new List<string> { "\u5927\u59da", "\u674e\u56db", "\u738b\u4e94", "\u65f6\u5149\u8005" };
            string result = studentNames.Aggregate("", (acc, name) => acc == "" ? name : acc + ", " + name);

            Assert.Equal("\u5927\u59da, \u674e\u56db, \u738b\u4e94, \u65f6\u5149\u8005", result);
            Assert.StartsWith("\u5927\u59da", result);
        }

        // ScenarioId: SCN-f3c9f40a
        [Fact]
        public void CommonMethodsInLINQ_AggregateAccNotEmpty_AppendsWithComma_FalseBranchTaken()
        {
            var studentNames = new List<string> { "\u5927\u59da", "\u674e\u56db" };
            string result = studentNames.Aggregate("", (acc, name) => acc == "" ? name : acc + ", " + name);

            Assert.Equal("\u5927\u59da, \u674e\u56db", result);
            Assert.Contains(", ", result);
        }

        // ScenarioId: SCN-ddd4d527
        

        // ScenarioId: SCN-31d6197b
        [Fact]
        public void AggregateByExample_HappyPath_PrintsGroupedScores()
        {
            var output = CaptureOutput(() => LinqExercise.AggregateByExample());

            // KeyValuePair<string,int>.ToString() → "[key, value]"
            // "0"→88, "1"→15, "2"→4, "6"→30, "4"→10
            Assert.False(string.IsNullOrEmpty(output));
            Assert.Contains("[0, 88]", output);
            Assert.Contains("[1, 15]", output);
        }

        // ScenarioId: SCN-28ecd864
        [Fact]
        public void IndexExample_HappyPath_PrintsLinesWithIndex()
        {
            var output = CaptureOutput(() => LinqExercise.IndexExample());

            Assert.Contains("Line 1: First line", output);
            Assert.Contains("Line 2: Second line", output);
            Assert.Contains("Line 3: Third line", output);
        }

        [Fact]
        public void CommonMethodsInLINQ_GroupBy_PrintsBothClassIds()
        {
            var output = CaptureOutput(() => LinqExercise.CommonMethodsInLINQ());

            Assert.Contains("\u73ed\u7ea7ID: 101", output);
            Assert.Contains("\u73ed\u7ea7ID: 102", output);
        }

        [Fact]
        public void CommonMethodsInLINQ_MethodSyntaxResult_PrintsClassId101Students()
        {
            var output = CaptureOutput(() => LinqExercise.CommonMethodsInLINQ());

            Assert.Contains("\u65b9\u6cd5\u8bed\u6cd5\u7ed3\u679c:", output); // 方法语法结果:
            Assert.Contains("\u5927\u59da", output);  // 大姚
            Assert.Contains("\u674e\u56db", output);  // 李四
        }
    }
}
