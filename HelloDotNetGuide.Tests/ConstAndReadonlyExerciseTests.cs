using System;
using System.IO;
using System.Reflection;
using Xunit;
using HelloDotNetGuide.CSharp语法;

namespace HelloDotNetGuide.Tests
{
    public class ConstAndReadonlyExerciseTests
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

        // ScenarioId: SCN-68026feb
        

        [Fact]
        public void UpdateApplicationNameValue_ReflectionUpdate_ChangesValue()
        {
            // Directly verify the reflection-based update works correctly
            var instance = new ConstAndReadonlyExercise();
            Assert.Equal("HelloDotNetGuide_V2", instance._applicationName);

            // Use BindingFlags to ensure we find the field
            var field = instance.GetType().GetField(
                "_applicationName",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.NotNull(field);
            field!.SetValue(instance, "HelloDotNetGuide_V3");

            Assert.Equal("HelloDotNetGuide_V3", instance._applicationName);
        }

        // ScenarioId: SCN-3800e010
        

        

        [Fact]
        public void MaxCount_IsZero()
        {
            Assert.Equal(0, ConstAndReadonlyExercise.MaxCount);
        }

        [Fact]
        public void CurrentUserRole_IsAdmin()
        {
            Assert.Equal(UserRole.Admin, ConstAndReadonlyExercise.CurrentUserRole);
        }

        [Fact]
        public void Constructor_SetsApplicationName_ToExpectedValue()
        {
            var instance = new ConstAndReadonlyExercise();

            Assert.Equal("HelloDotNetGuide_V2", instance._applicationName);
        }

        [Fact]
        public void Instance_SingletonProperty_ReturnsSameReference()
        {
            // Reset instance for clean test (using reflection)
            var instanceField = typeof(ConstAndReadonlyExercise)
                .GetField("_instance", BindingFlags.NonPublic | BindingFlags.Static);
            instanceField!.SetValue(null, null);

            var first = ConstAndReadonlyExercise.Instance;
            var second = ConstAndReadonlyExercise.Instance;

            Assert.NotNull(first);
            Assert.Same(first, second);
        }
    }
}
