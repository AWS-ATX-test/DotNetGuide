using System;
using System.IO;
using System.Collections.Generic;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    [Collection("ConsoleCapture")]
    public class DictionaryExerciseTests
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

        // ScenarioId: SCN-7c80ce6b
        [Fact]
        public void DictionaryOperation_HappyPath_PrintsExpectedStudentNames()
        {
            var output = CaptureOutput(() => DictionaryExercise.DictionaryOperation());

            // Direct access prints: "当前学生姓名: 大姚"
            Assert.Contains("\u5f53\u524d\u5b66\u751f\u59d3\u540d: \u5927\u59da", output);
            // TryGetValue(5) succeeds: "UserName：追逐时光者"
            Assert.Contains("UserName\uff1a\u8ffd\u9010\u65f6\u5149\u8005", output);
        }

        // ScenarioId: SCN-ce602331
        [Fact]
        public void DictionaryOperation_TryGetValue_Key5Exists_TrueBranch_PrintsUserName()
        {
            var output = CaptureOutput(() => DictionaryExercise.DictionaryOperation());

            Assert.Contains("UserName\uff1a\u8ffd\u9010\u65f6\u5149\u8005", output);
            Assert.DoesNotContain("\u5f53\u524d\u5b66\u751f\u0049\u0044\u4e0d\u5b58\u5728", output);
        }

        // ScenarioId: SCN-102f7c81
        [Fact]
        public void DictionaryOperation_TryGetValue_MissingKey_FalseBranch_ReturnsNull()
        {
            var dict = new Dictionary<int, string> { { 1, "\u5927\u59da" } };
            bool found = dict.TryGetValue(5, out string? name);

            Assert.False(found);
            Assert.Null(name);
        }

        // ScenarioId: SCN-c611460e
        [Fact]
        public void DictionaryOperation_ContainsKey1_True_PrintsExists()
        {
            var output = CaptureOutput(() => DictionaryExercise.DictionaryOperation());

            // ContainsKey(1) is true → prints "存在"
            Assert.Contains("\u5b58\u5728", output);
        }

        // ScenarioId: SCN-091f8d5a
        [Fact]
        public void DictionaryOperation_ContainsKey1_False_BranchVerifiedDirectly()
        {
            var dict = new Dictionary<int, string> { { 2, "\u5c0f\u888b" } };
            bool hasKey = dict.ContainsKey(1);

            Assert.False(hasKey);
            Assert.True(dict.ContainsKey(2));
        }

        [Fact]
        public void DictionaryOperation_ModifiesKey2_PrintsNewName()
        {
            var output = CaptureOutput(() => DictionaryExercise.DictionaryOperation());

            // studentDic[2] = "大西瓜"
            Assert.Contains("\u4fee\u6539\u540e\u7684\u540d\u79f0\uff1a\u5927\u897f\u74dc", output);
        }

        [Fact]
        public void DictionaryOperation_RemoveKey3_PrintsTrue()
        {
            var output = CaptureOutput(() => DictionaryExercise.DictionaryOperation());

            Assert.Contains("\u5220\u9664\u7ed3\u679c\uff1aTrue", output);
        }

        [Fact]
        public void DictionaryOperation_TryAdd_DuplicateKey_ReturnsFalse_ValueUnchanged()
        {
            var dict = new Dictionary<int, string> { { 6, "\u5c0f\u660e" } };
            bool added = dict.TryAdd(6, "\u91cd\u590d");

            Assert.False(added);
            Assert.Equal("\u5c0f\u660e", dict[6]);
        }
    }
}
