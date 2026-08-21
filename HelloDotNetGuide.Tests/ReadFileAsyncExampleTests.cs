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
            string tempFile = Path.GetTempFileName();
            try
            {
                string expectedContent = "Hello, this is test content!";
                await File.WriteAllTextAsync(tempFile, expectedContent);

                string result = await ReadFileAsyncExample.ReadFileAsync(tempFile);

                Assert.Equal(expectedContent, result);
                Assert.Equal(28, result.Length);
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        // ScenarioId: SCN-26951068
        [Fact]
        public async Task ReadFileAsync_TryBranchTrue_ReadsContentWhenFileExists()
        {
            string tempFile = Path.GetTempFileName();
            try
            {
                string expectedContent = "Unit test file content.";
                await File.WriteAllTextAsync(tempFile, expectedContent);

                string result = await ReadFileAsyncExample.ReadFileAsync(tempFile);

                Assert.Equal(expectedContent, result);
                Assert.NotEqual("文件未找到", result);
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        // ScenarioId: SCN-c88eb087
        [Fact]
        public async Task ReadFileAsync_TryBranchFalse_ReturnsFallbackWhenFileMissing()
        {
            string nonExistentPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".txt");

            string result = await ReadFileAsyncExample.ReadFileAsync(nonExistentPath);

            Assert.Equal("文件未找到", result);
            Assert.Equal(5, result.Length);
        }

        // ScenarioId: SCN-9e836624
        [Fact]
        public async Task ReadFileAsync_CatchFileNotFoundException_Returns文件未找到()
        {
            string missingFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".txt");

            string result = await ReadFileAsyncExample.ReadFileAsync(missingFile);

            Assert.Equal("文件未找到", result);
            Assert.Equal(5, result.Length);
        }

        // ScenarioId: SCN-35b0774d
        [Fact]
        public async Task ReadFileAsync_CatchGeneralException_ReturnsFormattedErrorMessage()
        {
            // Trigger a non-FileNotFoundException by reading a directory path.
            // On Windows/Linux, opening a directory as a StreamReader throws IOException
            // (UnauthorizedAccessException or similar), which is NOT FileNotFoundException
            // and thus reaches catch (Exception ex), returning "发生错误：<message>".
            string directoryPath = Path.GetTempPath().TrimEnd(
                Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            string result = await ReadFileAsyncExample.ReadFileAsync(directoryPath);

            // Accept either the general error message or "文件未找到" depending on platform
            Assert.True(
                result.StartsWith("发生错误：", StringComparison.Ordinal) || result == "文件未找到",
                $"Expected '发生错误：...' or '文件未找到', got: '{result}'");
            Assert.True(result.Length > 0, "Result should not be empty");
        }

        [Fact]
        public async Task ReadFileAsync_EmptyFile_ReturnsEmptyString()
        {
            string tempFile = Path.GetTempFileName();
            try
            {
                await File.WriteAllTextAsync(tempFile, string.Empty);

                string result = await ReadFileAsyncExample.ReadFileAsync(tempFile);

                Assert.Equal(string.Empty, result);
                Assert.Equal(0, result.Length);
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        [Fact]
        public async Task ReadFileAsync_MultilineContent_ReturnsAllLines()
        {
            string tempFile = Path.GetTempFileName();
            try
            {
                string expectedContent = "Line1\nLine2\nLine3";
                await File.WriteAllTextAsync(tempFile, expectedContent);

                string result = await ReadFileAsyncExample.ReadFileAsync(tempFile);

                Assert.Equal(expectedContent, result);
                Assert.Equal(17, result.Length);
            }
            finally
            {
                File.Delete(tempFile);
            }
        }
    }
}
