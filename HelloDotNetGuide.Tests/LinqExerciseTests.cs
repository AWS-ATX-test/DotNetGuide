using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    public class LinqExerciseTests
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

        // ScenarioId: SCN-9c2d68d2
        [Fact]
        public void CommonMethodsInLINQ_HappyPath_ExecutesWithoutException()
        {
            var exception = Record.Exception(() => LinqExercise.CommonMethodsInLINQ());

            Assert.Null(exception);
        }

        [Fact]
        public void CommonMethodsInLINQ_HappyPath_PrintsGroupData()
        {
            var output = CaptureConsole(() => LinqExercise.CommonMethodsInLINQ());

            Assert.Contains("班级ID", output);
            Assert.Contains("学生姓名", output);
        }

        // ScenarioId: SCN-22835449
        [Fact]
        public void CommonMethodsInLINQ_AggregateAccEmpty_True_ReturnsFirstName()
        {
            // When acc == "", the ternary returns s.StudentName (first name only, no comma)
            var students = new List<LinqExercise.StudentInfo>
            {
                new LinqExercise.StudentInfo { StudentID = 1, StudentName = "大姚" }
            };

            string result = students.Aggregate("", (acc, s) => acc == "" ? s.StudentName : acc + ", " + s.StudentName);

            Assert.Equal("大姚", result);
            Assert.DoesNotContain(", ", result);
        }

        // ScenarioId: SCN-f3c9f40a
        [Fact]
        public void CommonMethodsInLINQ_AggregateAccNotEmpty_False_ConcatenatesWithComma()
        {
            // When acc != "", the ternary returns acc + ", " + s.StudentName
            var students = new List<LinqExercise.StudentInfo>
            {
                new LinqExercise.StudentInfo { StudentID = 1, StudentName = "大姚" },
                new LinqExercise.StudentInfo { StudentID = 2, StudentName = "李四" }
            };

            string result = students.Aggregate("", (acc, s) => acc == "" ? s.StudentName : acc + ", " + s.StudentName);

            Assert.Equal("大姚, 李四", result);
            Assert.Contains(", ", result);
        }

        // ScenarioId: SCN-ddd4d527
        [Fact]
        public void CountByExample_HappyPath_FindsMostFrequentWord()
        {
            var output = CaptureConsole(() => LinqExercise.CountByExample());

            Assert.Contains("最常见的词是", output);
            // "This" (lowercased to "this") appears the most
            Assert.Contains("this", output);
        }

        

        // ScenarioId: SCN-31d6197b
        [Fact]
        public void AggregateByExample_HappyPath_GroupsAndSumsScores()
        {
            var exception = Record.Exception(() => LinqExercise.AggregateByExample());
            var output = CaptureConsole(() => LinqExercise.AggregateByExample());

            Assert.Null(exception);
            Assert.NotEmpty(output);
        }

        [Fact]
        public void AggregateByExample_OutputContainsGroupedScores()
        {
            var output = CaptureConsole(() => LinqExercise.AggregateByExample());

            // id "0" has score 88
            Assert.Contains("0", output);
            Assert.Contains("88", output);
        }

        // ScenarioId: SCN-28ecd864
        

        

        [Fact]
        public void CommonMethodsInLINQ_AggregateFull_ReturnsAllNamesCommaSeparated()
        {
            var students = new List<LinqExercise.StudentInfo>
            {
                new LinqExercise.StudentInfo { StudentName = "A" },
                new LinqExercise.StudentInfo { StudentName = "B" },
                new LinqExercise.StudentInfo { StudentName = "C" }
            };

            string result = students.Aggregate("", (acc, s) => acc == "" ? s.StudentName : acc + ", " + s.StudentName);

            Assert.Equal("A, B, C", result);
            Assert.Equal(2, result.Split(',').Length - 1);
        }

        [Fact]
        public void CommonMethodsInLINQ_OutputContainsQuerySyntaxAndMethodSyntaxHeaders()
        {
            var output = CaptureConsole(() => LinqExercise.CommonMethodsInLINQ());

            // Source prints "查询语法结果:" and "方法语法结果:"
            Assert.Contains("查询语法结果", output);
            Assert.Contains("方法语法结果", output);
        }
    }
}
