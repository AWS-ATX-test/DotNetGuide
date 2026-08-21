using System;
using System.IO;
using HelloDotNetGuide.常见算法;
using Xunit;

namespace HelloDotNetGuide.Tests
{
    public class 哈希查找算法Tests
    {
        // ScenarioId: SCN-01eb5821
        

        // ScenarioId: SCN-b3bb71d9
        [Fact]
        public void HashSearchFunctionRun_TryGetValue_True_PrintsFoundData()
        {
            // TryGetValue returns true when target exists in dictionary
            var sw = new StringWriter();
            var saved = Console.Out;
            Console.SetOut(sw);
            try { 哈希查找算法.HashSearchFunctionRun(1); }
            finally { Console.SetOut(saved); }

            var output = sw.ToString();
            Assert.Contains("Found Data: one", output);
            Assert.DoesNotContain("Not Found", output);
        }

        // ScenarioId: SCN-adc10fe4
        

        [Fact]
        public void HashSearchFunctionRun_TargetKey3_FindsThree()
        {
            var sw = new StringWriter();
            var saved = Console.Out;
            Console.SetOut(sw);
            try { 哈希查找算法.HashSearchFunctionRun(3); }
            finally { Console.SetOut(saved); }

            var output = sw.ToString();
            Assert.Contains("Found Data: three", output);
            Assert.DoesNotContain("Not Found", output);
        }
    }
}
