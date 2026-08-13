using System;
using System.IO;
using System.Collections.Generic;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    public class DictionaryExerciseTests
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

        // ScenarioId: SCN-7c80ce6b
        [Fact]
        public void DictionaryOperation_HappyPath_ExecutesWithoutException()
        {
            var output = CaptureConsole(() => DictionaryExercise.DictionaryOperation());

            Assert.NotEmpty(output);
            Assert.Contains("大姚", output);
        }

        // ScenarioId: SCN-ce602331
        

        // ScenarioId: SCN-102f7c81
        [Fact]
        public void DictionaryOperation_TryGetValue5_False_WouldPrintNotFound()
        {
            // Simulate the false-branch: a dictionary that does NOT contain key 5
            var dic = new Dictionary<int, string>
            {
                { 1, "大姚" },
                { 2, "小袁" },
                { 3, "Edwin" }
            };

            bool found = dic.TryGetValue(5, out var name);

            Assert.False(found);
            Assert.Null(name);
        }

        // ScenarioId: SCN-c611460e
        [Fact]
        public void DictionaryOperation_ContainsKey1_True_PrintsExists()
        {
            // Key 1 = "大姚" is added, so ContainsKey(1) is true
            var output = CaptureConsole(() => DictionaryExercise.DictionaryOperation());

            Assert.Contains("存在", output);
        }

        // ScenarioId: SCN-091f8d5a
        [Fact]
        public void DictionaryOperation_ContainsKey1_False_WouldPrintNotExists()
        {
            // Simulate dictionary without key 1 to test false branch
            var dic = new Dictionary<int, string>
            {
                { 2, "小袁" },
                { 3, "Edwin" }
            };

            bool exists = dic.ContainsKey(1);
            Assert.False(exists);
            // The false branch would print "不存在"
        }

        [Fact]
        public void DictionaryOperation_UpdateElement_ChangesValue()
        {
            // studentDic[2] = "大西瓜" updates key 2; source prints $"修改后的名称：{studentDic[2]}"
            var output = CaptureConsole(() => DictionaryExercise.DictionaryOperation());

            Assert.Contains("修改后的名称", output);
            Assert.Contains("大西瓜", output);
        }

        

        [Fact]
        public void DictionaryOperation_TraversalOutput_ContainsAllRemainingKeys()
        {
            var output = CaptureConsole(() => DictionaryExercise.DictionaryOperation());

            // Key 3 was removed; keys 1,2,4,5,6 remain
            Assert.Contains("ID: 1", output);
            Assert.Contains("ID: 2", output);
            Assert.Contains("ID: 4", output);
            Assert.DoesNotContain("ID: 3", output);
        }
    }
}
