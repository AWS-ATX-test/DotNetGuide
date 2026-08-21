using System;
using System.Text.RegularExpressions;
using Xunit;
using HelloDotNetGuide.正则表达式;

namespace HelloDotNetGuide.Tests
{
    public class RegularExpressionsTests
    {
        // ScenarioId: SCN-a57b469c
        [Fact]
        public void ExtractUrl_HappyPath_MatchesValidGitHubUrl()
        {
            string url = "https://github.com/YSGStudyHards/DotNetGuide";
            string pattern = @"^https?://(?:[a-zA-Z]|[0-9]|[$-_@.&+]|[!*\(\),]|(?:%[0-9a-fA-F][0-9a-fA-F]))+$";
            var regex = new Regex(pattern);

            Match match = regex.Match(url);

            Assert.True(match.Success);
            Assert.Equal("https://github.com/YSGStudyHards/DotNetGuide", match.Value);
        }

        // ScenarioId: SCN-8f4e582c
        [Fact]
        public void ExtractUrl_DefensiveGuard_MatchSuccessFalse_WhenNoUrlFound()
        {
            // Guard: if (match.Success) evaluates FALSE when input is not a URL
            string notAUrl = "This is just plain text without any URL.";
            string pattern = @"^https?://(?:[a-zA-Z]|[0-9]|[$-_@.&+]|[!*\(\),]|(?:%[0-9a-fA-F][0-9a-fA-F]))+$";
            var regex = new Regex(pattern);

            Match match = regex.Match(notAUrl);

            Assert.False(match.Success);
            Assert.Equal(string.Empty, match.Value);
        }

        [Fact]
        public void ExtractUrl_HttpUrl_AlsoMatches()
        {
            string url = "http://example.com/path";
            string pattern = @"^https?://(?:[a-zA-Z]|[0-9]|[$-_@.&+]|[!*\(\),]|(?:%[0-9a-fA-F][0-9a-fA-F]))+$";
            var regex = new Regex(pattern);

            Match match = regex.Match(url);

            Assert.True(match.Success);
            Assert.Equal("http://example.com/path", match.Value);
        }

        // ScenarioId: SCN-741d1937
        [Fact]
        public void VerifyEmailAddress_HappyPath_ValidEmailIsValid()
        {
            string email = "edwin.doe@qq.com";
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            var regex = new Regex(pattern);

            bool isValid = regex.IsMatch(email);

            Assert.True(isValid);
            Assert.Equal(true, isValid);
        }

        [Fact]
        public void VerifyEmailAddress_InvalidEmail_ReturnsFalse()
        {
            string invalidEmail = "not-an-email";
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            var regex = new Regex(pattern);

            bool isValid = regex.IsMatch(invalidEmail);

            Assert.False(isValid);
            Assert.Equal(false, isValid);
        }

        // ScenarioId: SCN-bc803239
        [Fact]
        public void VerifyMobilePhone_HappyPath_ValidChineseMobileIsValid()
        {
            string mobile = "13812345678";
            string pattern = @"^1[3-9]\d{9}$";
            var regex = new Regex(pattern);

            bool isValid = regex.IsMatch(mobile);

            Assert.True(isValid);
            Assert.Equal(true, isValid);
        }

        [Fact]
        public void VerifyMobilePhone_InvalidNumber_ReturnsFalse()
        {
            string invalidMobile = "12345678901";
            string pattern = @"^1[3-9]\d{9}$";
            var regex = new Regex(pattern);

            bool isValid = regex.IsMatch(invalidMobile);

            Assert.False(isValid);
            Assert.Equal(false, isValid);
        }

        // ScenarioId: SCN-b9234032
        [Fact]
        public void ReplaceText_HappyPath_ReplacesDateFormatCorrectly()
        {
            string input = "The date is 2024/12/16.";
            string pattern = @"(\d{4})/(\d{2})/(\d{2})";
            string replacement = "$1-$2-$3";
            var regex = new Regex(pattern);

            string result = regex.Replace(input, replacement);

            Assert.Equal("The date is 2024-12-16.", result);
            Assert.Equal(23, result.Length);
        }

        [Fact]
        public void ReplaceText_NoDateInInput_ReturnsInputUnchanged()
        {
            string input = "No date here.";
            string pattern = @"(\d{4})/(\d{2})/(\d{2})";
            string replacement = "$1-$2-$3";
            var regex = new Regex(pattern);

            string result = regex.Replace(input, replacement);

            Assert.Equal("No date here.", result);
            Assert.Equal(13, result.Length);
        }

        // ScenarioId: SCN-56ac5324
        [Fact]
        public void SplitString_HappyPath_SplitsOnSemicolonAndComma()
        {
            string pattern = @"[;,]";
            string input = "apple;banana,orange;grape";
            var regex = new Regex(pattern);

            string[] substrings = regex.Split(input);

            Assert.Equal(4, substrings.Length);
            Assert.Equal("apple", substrings[0]);
            Assert.Equal("banana", substrings[1]);
            Assert.Equal("orange", substrings[2]);
            Assert.Equal("grape", substrings[3]);
        }

        [Fact]
        public void SplitString_NoDelimiters_ReturnsSingleElement()
        {
            string pattern = @"[;,]";
            string input = "nospace";
            var regex = new Regex(pattern);

            string[] substrings = regex.Split(input);

            Assert.Single(substrings);
            Assert.Equal("nospace", substrings[0]);
        }
    }
}
