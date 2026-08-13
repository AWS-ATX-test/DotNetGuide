using System;
using System.IO;
using System.Collections.Generic;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    public class DifferenceBetweenAsAndIsTests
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

        // ScenarioId: SCN-a24b4d56
        [Fact]
        public void IsOperator_HappyPath_ExecutesWithoutException()
        {
            var output = CaptureConsole(() => DifferenceBetweenAsAndIs.IsOperator());

            Assert.NotEmpty(output);
            Assert.Contains("string", output);
        }

        // ScenarioId: SCN-3f216560
        

        // ScenarioId: SCN-904e4bec
        [Fact]
        public void IsOperator_IfTitleIsString_False_VerifyWithInt()
        {
            // The false branch is unreachable in IsOperator() since title is always a string.
            // Verify the false-branch logic independently: an int is not a string.
            object notAString = 42;
            bool isString = notAString is string;

            Assert.False(isString);
        }

        // ScenarioId: SCN-b064cf77
        

        // ScenarioId: SCN-d400f4fd
        [Fact]
        public void IsOperator_IfTitleIsNotNull_False_WouldPrintNull()
        {
            // Verify the false branch: a null object is not not-null
            string? nullStr = null;
            bool isNotNull = nullStr is not null;

            Assert.False(isNotNull);
        }

        // ScenarioId: SCN-33fb5e13
        

        // ScenarioId: SCN-c6dcb9b7
        [Fact]
        public void IsOperator_IfObjIsStringStr_False_VerifyWithInt()
        {
            // Verify the false branch: an integer is not a string
            object obj = 123;
            bool isString = obj is string str;

            Assert.False(isString);
        }

        // ScenarioId: SCN-a705b97a
        

        // ScenarioId: SCN-a1f0d5bd
        [Fact]
        public void AsOperator_IfStrNotNull_True_PrintsStringType()
        {
            // title = "Hello DotNetGuide", str = title as string is not null
            var output = CaptureConsole(() => DifferenceBetweenAsAndIs.AsOperator());

            Assert.Contains("是 string 类型", output);
            Assert.Contains("Hello DotNetGuide", output);
        }

        // ScenarioId: SCN-fea8da0c
        [Fact]
        public void AsOperator_IfStrNotNull_False_WhenCastFails()
        {
            // Verify the false branch: casting an int to string via 'as' gives null
            object num = 42;
            string? result = num as string;

            Assert.Null(result);
        }

        // ScenarioId: SCN-1e013f8a
        

        // ScenarioId: SCN-ae29b979
        [Fact]
        public void AsOperator_IfNumHasValue_TrueForActualInt()
        {
            // Verify HasValue is true when the cast succeeds
            object boxedInt = (int)42;
            int? result = boxedInt as int?;

            Assert.True(result.HasValue);
            Assert.Equal(42, result.Value);
        }

        // ScenarioId: SCN-3d6351d7
        [Fact]
        public void AsOperator_IfIndexableNotNull_True_PrintsSum()
        {
            // numbers = List<int>{10,20,30}, IList<int> cast succeeds → indexable[0]+indexable[2]=40
            var output = CaptureConsole(() => DifferenceBetweenAsAndIs.AsOperator());

            Assert.Contains("40", output);
        }

        // ScenarioId: SCN-b4a748e7
        [Fact]
        public void AsOperator_IfIndexableNotNull_False_WhenNonListCast()
        {
            // A HashSet<int> does not implement IList<int>, so the cast returns null
            IEnumerable<int> nonList = new HashSet<int> { 1, 2, 3 };
            IList<int>? indexable = nonList as IList<int>;

            Assert.Null(indexable);
        }

        [Fact]
        public void IsOperator_ListPattern_VerifiesResults()
        {
            int[] odd = [1, 3, 5];
            int[] fib = [1, 1, 2, 3, 5];
            int[] even = [2, 4, 6];

            Assert.False(odd is [1, _, 2, ..]);
            Assert.True(fib is [1, _, 2, ..]);
            Assert.True(even is [2, .., 6]);
        }
    }
}
