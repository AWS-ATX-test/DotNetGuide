using System;
using System.IO;
using System.Reflection;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    [Collection("ConsoleCapture")]
    public class ConstAndReadonlyExerciseTests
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

        // ScenarioId: SCN-68026feb
        [Fact]
        public void UpdateApplicationNameValue_HappyPath_ModifiesReadonlyFieldViaReflection()
        {
            var output = CaptureOutput(() => ConstAndReadonlyExercise.UpdateApplicationNameValue());

            // Initial value "HelloDotNetGuide_V2" and modified "HelloDotNetGuide_V3" both appear
            Assert.Contains("HelloDotNetGuide_V2", output);
            Assert.Contains("HelloDotNetGuide_V3", output);
        }

        // ScenarioId: SCN-3800e010
        

        [Fact]
        public void Constructor_InitializesApplicationName_ToExpectedValue()
        {
            var instance = new ConstAndReadonlyExercise();

            Assert.Equal("HelloDotNetGuide_V2", instance._applicationName);
            Assert.Equal(0, ConstAndReadonlyExercise.MaxCount);
        }

        [Fact]
        public void MaxCount_And_CurrentUserRole_HaveExpectedValues()
        {
            Assert.Equal(0, ConstAndReadonlyExercise.MaxCount);
            Assert.Equal(UserRole.Admin, ConstAndReadonlyExercise.CurrentUserRole);
        }

        [Fact]
        public void Instance_Singleton_ReturnsSameInstance_WithCorrectName()
        {
            var first = ConstAndReadonlyExercise.Instance;
            var second = ConstAndReadonlyExercise.Instance;

            Assert.Same(first, second);
            Assert.Equal("HelloDotNetGuide_V2", first._applicationName);
        }

        [Fact]
        public void UpdateApplicationNameValue_PrintsInitialThenModified_InOrder()
        {
            var output = CaptureOutput(() => ConstAndReadonlyExercise.UpdateApplicationNameValue());

            // Both strings appear in the output; V3 appears after V2
            int v2Index = output.IndexOf("HelloDotNetGuide_V2", StringComparison.Ordinal);
            int v3Index = output.IndexOf("HelloDotNetGuide_V3", StringComparison.Ordinal);
            Assert.True(v2Index >= 0, "Initial value 'HelloDotNetGuide_V2' not found");
            Assert.True(v3Index >= 0, "Modified value 'HelloDotNetGuide_V3' not found");
            // V2 appears first (initial line), V3 appears after (modified line)
            Assert.True(v3Index > v2Index, "Modified value should appear after initial value");
        }
    }
}
