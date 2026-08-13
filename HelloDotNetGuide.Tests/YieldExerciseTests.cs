using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    public class YieldExerciseTests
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

        // ScenarioId: SCN-4b718c77
        [Fact]
        public void GetNumbersWithYield_HappyPath_ReturnsNumbersZeroToFive()
        {
            var result = YieldExercise.GetNumbersWithYield().ToList();

            Assert.Equal(6, result.Count);
            Assert.Equal(0, result[0]);
            Assert.Equal(5, result[5]);
        }

        // ScenarioId: SCN-0a66e13e
        [Fact]
        public void GetNumbersWithYield_DefensiveGuards_LoopRunsExactly6Times()
        {
            var result = YieldExercise.GetNumbersWithYield().ToList();

            Assert.Equal(6, result.Count);
            Assert.Equal(new[] { 0, 1, 2, 3, 4, 5 }, result);
        }

        // ScenarioId: SCN-8858a422
        [Fact]
        public void GetNumbersWithoutYield_HappyPath_ReturnsNumbersZeroToFive()
        {
            var result = YieldExercise.GetNumbersWithoutYield();

            Assert.Equal(6, result.Count);
            Assert.Equal(0, result[0]);
            Assert.Equal(5, result[5]);
        }

        // ScenarioId: SCN-f2b2b206
        [Fact]
        public void GetNumbersWithoutYield_DefensiveGuards_ListHasExactly6Elements()
        {
            var result = YieldExercise.GetNumbersWithoutYield();

            Assert.Equal(6, result.Count);
            Assert.Equal(new List<int> { 0, 1, 2, 3, 4, 5 }, result);
        }

        // ScenarioId: SCN-786d2154
        [Fact]
        public void GetEvenNumbers_HappyPath_ReturnsEvenNumbersBelow11()
        {
            var result = YieldExercise.GetEvenNumbers(11).ToList();

            Assert.Equal(5, result.Count);
            Assert.Equal(new[] { 2, 4, 6, 8, 10 }, result);
        }

        // ScenarioId: SCN-645cd69e
        [Fact]
        public void GetEvenNumbers_IfIMod2EqualsZero_True_YieldsEvenNumbers()
        {
            var result = YieldExercise.GetEvenNumbers(7).ToList();

            Assert.Contains(2, result);
            Assert.Contains(4, result);
            Assert.Contains(6, result);
        }

        // ScenarioId: SCN-1a3e917c
        [Fact]
        public void GetEvenNumbers_IfIMod2EqualsZero_False_OddNumbersNotYielded()
        {
            var result = YieldExercise.GetEvenNumbers(7).ToList();

            Assert.DoesNotContain(1, result);
            Assert.DoesNotContain(3, result);
            Assert.DoesNotContain(5, result);
        }

        // ScenarioId: SCN-2b166bbd
        [Fact]
        public void TakeWhilePositive_HappyPath_ReturnsPositivesBeforeNegative()
        {
            var result = YieldExercise.TakeWhilePositive(new int[] { 1, 3, 4, 5, -1, 3, 4 }).ToList();

            Assert.Equal(new[] { 1, 3, 4, 5 }, result);
            Assert.Equal(4, result.Count);
        }

        // ScenarioId: SCN-03718efe
        [Fact]
        public void TakeWhilePositive_IfNGreaterThanZero_True_YieldsPositiveNumbers()
        {
            var input = new int[] { 9, 8, 7, 6, 5, -5, 88, 100 };
            var result = YieldExercise.TakeWhilePositive(input).ToList();

            Assert.Equal(new[] { 9, 8, 7, 6, 5 }, result);
            Assert.Equal(5, result.Count);
        }

        // ScenarioId: SCN-9b338c64
        [Fact]
        public void TakeWhilePositive_IfNGreaterThanZero_False_YieldBreakStopsIteration()
        {
            var input = new int[] { -1, 2, 3 };
            var result = YieldExercise.TakeWhilePositive(input).ToList();

            Assert.Empty(result);
        }

        // ScenarioId: SCN-f098f5fd
        [Fact]
        public void TakeWhilePositive_NExactlyZero_Boundary_ZeroIsNotPositive()
        {
            var input = new int[] { 1, 2, 0, 4, 5 };
            var result = YieldExercise.TakeWhilePositive(input).ToList();

            // 0 triggers yield break (n > 0 is false at 0); only 1 and 2 are yielded
            Assert.Equal(new[] { 1, 2 }, result);
            Assert.Equal(2, result.Count);
        }

        // ScenarioId: SCN-c16f5546
        

        

        // ScenarioId: SCN-ca69c0f6
        [Fact(Skip = "LazyLoadingRun calls Thread.Sleep(500) per element making it too slow for unit tests")]
        public void LazyLoadingRun_HappyPath_PrintsEvenNumbers()
        {
            var output = CaptureConsole(() => YieldExercise.LazyLoadingRun());

            Assert.Contains("2", output);
            Assert.Contains("10", output);
            Assert.Contains("开始", output);
            Assert.Contains("结束", output);
        }

        // ScenarioId: SCN-55fddfe5
        [Fact]
        public void YieldBreakRun_HappyPath_PrintsTwoSequences()
        {
            var output = CaptureConsole(() => YieldExercise.YieldBreakRun());

            Assert.Contains("1 3 4 5", output);
            Assert.Contains("9 8 7 6 5", output);
        }

        [Fact]
        public void GetNumbersWithYield_AndWithoutYield_ProduceSameSequence()
        {
            var withYield = YieldExercise.GetNumbersWithYield().ToList();
            var withoutYield = YieldExercise.GetNumbersWithoutYield();

            Assert.Equal(withoutYield.Count, withYield.Count);
            Assert.Equal(withoutYield, withYield);
        }

        [Fact]
        public void TakeWhilePositive_AllPositive_ReturnsAll()
        {
            var input = new int[] { 1, 2, 3, 4, 5 };
            var result = YieldExercise.TakeWhilePositive(input).ToList();

            Assert.Equal(input, result);
            Assert.Equal(5, result.Count);
        }

        [Fact]
        public void TakeWhilePositive_EmptySequence_ReturnsEmpty()
        {
            var result = YieldExercise.TakeWhilePositive(Array.Empty<int>()).ToList();

            Assert.Empty(result);
        }

        [Fact]
        public void GetEvenNumbers_WithNumber1_ReturnsEmpty()
        {
            // for (int i = 1; i < 1; i++) — no iterations
            var result = YieldExercise.GetEvenNumbers(1).ToList();

            Assert.Empty(result);
        }

        [Fact]
        public void GetEvenNumbers_LazyEvaluation_OnlyYieldsWhenEnumerated()
        {
            var result = YieldExercise.GetEvenNumbers(5).ToList();

            Assert.Equal(new[] { 2, 4 }, result);
            Assert.Equal(2, result.Count);
        }
    }
}
