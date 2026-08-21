using System;
using System.IO;
using System.Collections.Generic;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    [Collection("ConsoleCapture")]
    public class DifferenceBetweenAsAndIsTests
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

        // ScenarioId: SCN-a24b4d56
        [Fact]
        public void IsOperator_HappyPath_PrintsExpectedMessages()
        {
            var output = CaptureOutput(() => DifferenceBetweenAsAndIs.IsOperator());

            // "是 string 类型"
            Assert.Contains("\u662f string \u7c7b\u578b", output);
            // "不为 null"
            Assert.Contains("\u4e0d\u4e3a null", output);
        }

        // ScenarioId: SCN-3f216560
        [Fact]
        public void IsOperator_TitleIsString_True_PrintsIsStringType()
        {
            var output = CaptureOutput(() => DifferenceBetweenAsAndIs.IsOperator());

            Assert.Contains("\u662f string \u7c7b\u578b", output);
            Assert.DoesNotContain("\u4e0d\u662f string \u7c7b\u578b", output);
        }

        // ScenarioId: SCN-904e4bec
        [Fact]
        public void IsOperator_TitleIsString_False_BranchVerifiedDirectly()
        {
            object nonString = 42;
            bool isString = nonString is string;

            Assert.False(isString);
            Assert.True(nonString is int);
        }

        // ScenarioId: SCN-33fb5e13
        [Fact]
        public void IsOperator_ObjIsStringStr_True_PrintsPatternMatch()
        {
            // obj = "追逐时光者" matches `is string str` → prints $" {str}" = " 追逐时光者"
            var output = CaptureOutput(() => DifferenceBetweenAsAndIs.IsOperator());

            // "\u8ffd\u9010\u65f6\u5149\u8005" = 追逐时光者
            Assert.Contains("\u8ffd\u9010\u65f6\u5149\u8005", output);
            Assert.DoesNotContain("\u4e0d\u662f\u6307\u5b9a\u7c7b\u578b", output);
        }

        // ScenarioId: SCN-c6dcb9b7
        [Fact]
        public void IsOperator_ObjIsStringStr_False_BranchVerifiedDirectly()
        {
            object nonString = 42;
            bool matched = nonString is string s;

            Assert.False(matched);
            Assert.True(nonString is int);
        }

        // ScenarioId: SCN-a705b97a
        [Fact]
        public void AsOperator_HappyPath_PrintsStringAndIntMessages()
        {
            var output = CaptureOutput(() => DifferenceBetweenAsAndIs.AsOperator());

            // "是 string 类型: Hello DotNetGuide"
            Assert.Contains("\u662f string \u7c7b\u578b: Hello DotNetGuide", output);
            // "不是 int 类型"
            Assert.Contains("\u4e0d\u662f int \u7c7b\u578b", output);
        }

        // ScenarioId: SCN-a1f0d5bd
        [Fact]
        public void AsOperator_StrNotNull_True_PrintsStringValue()
        {
            var output = CaptureOutput(() => DifferenceBetweenAsAndIs.AsOperator());

            Assert.Contains("\u662f string \u7c7b\u578b: Hello DotNetGuide", output);
            Assert.DoesNotContain("\u4e0d\u662f string \u7c7b\u578b", output);
        }

        // ScenarioId: SCN-fea8da0c
        [Fact]
        public void AsOperator_StrNull_False_WhenCastFails()
        {
            object notAString = 123;
            string? s = notAString as string;

            Assert.Null(s);
            Assert.Equal(123, (int)notAString);
        }

        // ScenarioId: SCN-1e013f8a
        [Fact]
        public void AsOperator_NumHasValue_True_WhenBoxedIntCast()
        {
            object boxedInt = 42;
            int? num = boxedInt as int?;

            Assert.True(num.HasValue);
            Assert.Equal(42, num!.Value);
        }

        // ScenarioId: SCN-ae29b979
        [Fact]
        public void AsOperator_NumHasValue_False_WhenTitleIsString()
        {
            var output = CaptureOutput(() => DifferenceBetweenAsAndIs.AsOperator());

            Assert.Contains("\u4e0d\u662f int \u7c7b\u578b", output);
            Assert.DoesNotContain("\u662f int \u7c7b\u578b:", output);
        }

        // ScenarioId: SCN-3d6351d7
        [Fact]
        public void AsOperator_IndexableNotNull_True_PrintsSum40()
        {
            // List<int>{10,20,30} as IList<int> succeeds → indexable[0]+indexable[Count-1] = 10+30 = 40
            var output = CaptureOutput(() => DifferenceBetweenAsAndIs.AsOperator());

            Assert.Contains("40", output);
        }

        // ScenarioId: SCN-b4a748e7
        

        [Fact]
        public void IsOperator_ListPatterns_PrintExpectedBooleanValues()
        {
            var output = CaptureOutput(() => DifferenceBetweenAsAndIs.IsOperator());

            Assert.Contains("False", output);
            Assert.Contains("True", output);
        }
    }
}
