using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;
using HelloDotNetGuide.异步多线程编程;

namespace HelloDotNetGuide.Tests
{
    public class ReadFileAsyncExampleTests
    {
        // ScenarioId: SCN-afef2591
        [Fact]
        public async Task ReadFileAsync_HappyPath_ReturnsFileContent()
        {
            // Arrange: create a temporary file with known content
            string tempFile = Path.GetTempFileName();
            string expectedContent = "Hello, World! This is test content.";
            await File.WriteAllTextAsync(tempFile, expectedContent);

            try
            {
                // Act
                string result = await ReadFileAsyncExample.ReadFileAsync(tempFile);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(expectedContent, result);
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        // ScenarioId: SCN-9e836624
        [Fact]
        public async Task ReadFileAsync_HandlesFileNotFoundException_ReturnsFallbackMessage()
        {
            // Arrange: use a path that definitely does not exist
            string nonExistentPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".txt");

            // Act
            string result = await ReadFileAsyncExample.ReadFileAsync(nonExistentPath);

            // Assert: the FileNotFoundException handler returns "文件未找到"
            Assert.NotNull(result);
            Assert.Equal("文件未找到", result);
        }

        // ScenarioId: SCN-26951068
        [Fact]
        public async Task ReadFileAsync_TryBranchTrue_ReadsContentSuccessfully()
        {
            // When the file exists, the try branch succeeds and returns the file content
            string tempFile = Path.GetTempFileName();
            string expectedContent = "Branch true: file content";
            await File.WriteAllTextAsync(tempFile, expectedContent);

            try
            {
                // Act
                string result = await ReadFileAsyncExample.ReadFileAsync(tempFile);

                // Assert: try branch ran, content was read (catch branch did NOT run)
                Assert.NotNull(result);
                Assert.Equal(expectedContent, result);
                // Verify it's NOT an error message (catch branch did not execute)
                Assert.DoesNotContain("文件未找到", result);
                Assert.DoesNotContain("发生错误", result);
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        // ScenarioId: SCN-c88eb087
        [Fact]
        public async Task ReadFileAsync_TryBranchFalse_CatchBranchHandlesException()
        {
            // When the file does not exist, the try block throws and the catch branch runs
            string nonExistentPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".txt");

            // Act
            string result = await ReadFileAsyncExample.ReadFileAsync(nonExistentPath);

            // Assert: catch branch ran (try branch did NOT succeed)
            Assert.NotNull(result);
            // The false-branch returned an error message, NOT file content
            Assert.Equal("文件未找到", result);
        }

        // ScenarioId: SCN-35b0774d
        [Fact]
        public async Task ReadFileAsync_HandlesGeneralException_ReturnsErrorMessage()
        {
            // Arrange: pass an invalid path that causes a general exception 
            // (not FileNotFoundException but something like an invalid path format)
            string invalidPath = string.Empty; // Empty string causes ArgumentException

            // Act
            string result = await ReadFileAsyncExample.ReadFileAsync(invalidPath);

            // Assert: general exception handler returned the error message prefix
            Assert.NotNull(result);
            Assert.StartsWith("发生错误：", result);
        }

        [Fact]
        public async Task ReadFileAsync_EmptyFile_ReturnsEmptyString()
        {
            // Arrange: file exists but is empty
            string tempFile = Path.GetTempFileName();
            await File.WriteAllTextAsync(tempFile, string.Empty);

            try
            {
                // Act
                string result = await ReadFileAsyncExample.ReadFileAsync(tempFile);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(string.Empty, result);
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        [Fact]
        public async Task ReadFileAsync_MultiLineContent_ReturnsAllContent()
        {
            // Arrange
            string tempFile = Path.GetTempFileName();
            string expectedContent = "Line 1\nLine 2\nLine 3";
            await File.WriteAllTextAsync(tempFile, expectedContent);

            try
            {
                // Act
                string result = await ReadFileAsyncExample.ReadFileAsync(tempFile);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(expectedContent, result);
                Assert.Contains("Line 1", result);
                Assert.Contains("Line 3", result);
            }
            finally
            {
                File.Delete(tempFile);
            }
        }
    }
}
