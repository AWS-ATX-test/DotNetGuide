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

        // ScenarioId: SCN-4b718c77
        [Fact]
        public void GetNumbersWithYield_HappyPath_ReturnsSequence0to5()
        {
            var result = YieldExercise.GetNumbersWithYield().ToList();

            Assert.Equal(6, result.Count);
            Assert.Equal(new[] { 0, 1, 2, 3, 4, 5 }, result);
        }

        // ScenarioId: SCN-0a66e13e
        [Fact]
        public void GetNumbersWithYield_DefensiveGuards_ExactlyOneSixElements_BoundaryRespected()
        {
            // The guard is i < 6, so exactly 6 elements are yielded (0..5).
            var result = YieldExercise.GetNumbersWithYield().ToList();

            Assert.Equal(6, result.Count);
            Assert.Equal(0, result[0]);
            Assert.Equal(5, result[5]);
        }

        // ScenarioId: SCN-8858a422
        [Fact]
        public void GetNumbersWithoutYield_HappyPath_ReturnsList0to5()
        {
            var result = YieldExercise.GetNumbersWithoutYield();

            Assert.Equal(6, result.Count);
            Assert.Equal(new List<int> { 0, 1, 2, 3, 4, 5 }, result);
        }

        // ScenarioId: SCN-f2b2b206
        [Fact]
        public void GetNumbersWithoutYield_DefensiveGuards_ExactlySixElements_BoundaryRespected()
        {
            var result = YieldExercise.GetNumbersWithoutYield();

            Assert.Equal(6, result.Count);
            Assert.Equal(0, result.First());
            Assert.Equal(5, result.Last());
        }

        // ScenarioId: SCN-786d2154
        [Fact]
        public void GetEvenNumbers_HappyPath_ReturnsOnlyEvenNumbersUpTo10()
        {
            var result = YieldExercise.GetEvenNumbers(11).ToList();

            // Even numbers in [1, 11): 2, 4, 6, 8, 10
            Assert.Equal(new[] { 2, 4, 6, 8, 10 }, result);
            Assert.Equal(5, result.Count);
        }

        // ScenarioId: SCN-645cd69e
        [Fact]
        public void GetEvenNumbers_IfModuloTrue_YieldsEvenNumbersOnly()
        {
            // When i % 2 == 0 is TRUE, the number is yielded
            var result = YieldExercise.GetEvenNumbers(5).ToList();

            Assert.Contains(2, result);
            Assert.Contains(4, result);
            Assert.DoesNotContain(1, result);
            Assert.DoesNotContain(3, result);
        }

        // ScenarioId: SCN-1a3e917c
        [Fact]
        public void GetEvenNumbers_IfModuloFalse_OddNumbersNotYielded()
        {
            var result = YieldExercise.GetEvenNumbers(6).ToList();

            // Odd numbers must not appear
            Assert.DoesNotContain(1, result);
            Assert.DoesNotContain(3, result);
            Assert.DoesNotContain(5, result);
            Assert.Contains(2, result);
            Assert.Contains(4, result);
        }

        // ScenarioId: SCN-2b166bbd
        [Fact]
        public void TakeWhilePositive_HappyPath_StopsAtFirstNegative()
        {
            var result = YieldExercise.TakeWhilePositive(new[] { 1, 3, 4, 5, -1, 3, 4 }).ToList();

            Assert.Equal(new[] { 1, 3, 4, 5 }, result);
            Assert.Equal(4, result.Count);
        }

        // ScenarioId: SCN-03718efe
        [Fact]
        public void TakeWhilePositive_IfNGreaterThan0_True_AllPositivesYielded()
        {
            var result = YieldExercise.TakeWhilePositive(new[] { 5, 10, 15 }).ToList();

            Assert.Equal(new[] { 5, 10, 15 }, result);
            Assert.Equal(3, result.Count);
        }

        // ScenarioId: SCN-9b338c64
        [Fact]
        public void TakeWhilePositive_IfNGreaterThan0_False_YieldBreakOnNegative()
        {
            var result = YieldExercise.TakeWhilePositive(new[] { 9, 8, 7, 6, 5, -5, 88, 100 }).ToList();

            Assert.Equal(new[] { 9, 8, 7, 6, 5 }, result);
            Assert.DoesNotContain(88, result);
            Assert.DoesNotContain(100, result);
        }

        // ScenarioId: SCN-f098f5fd
        [Fact]
        public void TakeWhilePositive_BoundaryZero_ZeroIsNotYielded_GreaterThanNotGreaterThanOrEqual()
        {
            // n == 0: n > 0 is FALSE (not >=), so yield break fires at zero
            var result = YieldExercise.TakeWhilePositive(new[] { 1, 2, 0, 3, 4 }).ToList();

            // Stops at 0 (yield break) — 0, 3, 4 are NOT yielded
            Assert.Equal(new[] { 1, 2 }, result);
            Assert.DoesNotContain(0, result);
            Assert.DoesNotContain(3, result);
        }

        // ScenarioId: SCN-c16f5546
        

        // ScenarioId: SCN-ca69c0f6
        

        // ScenarioId: SCN-55fddfe5
        [Fact]
        public void YieldBreakRun_HappyPath_PrintsBothSequences()
        {
            var output = CaptureOutput(() => YieldExercise.YieldBreakRun());

            Assert.Contains("1 3 4 5", output);
            Assert.Contains("9 8 7 6 5", output);
        }

        [Fact]
        public void GetNumbersWithYield_AndWithoutYield_ProduceIdenticalSequences()
        {
            var withYield = YieldExercise.GetNumbersWithYield().ToList();
            var withoutYield = YieldExercise.GetNumbersWithoutYield();

            Assert.Equal(withoutYield.Count, withYield.Count);
            Assert.Equal(withoutYield, withYield);
        }
    }
}
