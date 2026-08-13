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
        public void ExtractUrl_HappyPath_CompletesWithoutException()
        {
            // ExtractUrl uses a hardcoded valid URL; when match succeeds, writes Found URL
            var exception = Record.Exception(() => RegularExpressions.ExtractUrl());

            Assert.Null(exception);
            // Verify the URL pattern matches the hardcoded URL
            string url = "https://github.com/YSGStudyHards/DotNetGuide";
            string pattern = @"^https?://(?:[a-zA-Z]|[0-9]|[$-_@.&+]|[!*\(\),]|(?:%[0-9a-fA-F][0-9a-fA-F]))+$";
            var regex = new Regex(pattern);
            Match match = regex.Match(url);
            Assert.True(match.Success);
            Assert.Equal(url, match.Value);
        }

        // ScenarioId: SCN-1b414933
        [Fact]
        public void ExtractUrl_BranchTrue_MatchSucceedsForValidUrl()
        {
            // When a valid URL is given, match.Success is TRUE
            string url = "https://github.com/YSGStudyHards/DotNetGuide";
            string pattern = @"^https?://(?:[a-zA-Z]|[0-9]|[$-_@.&+]|[!*\(\),]|(?:%[0-9a-fA-F][0-9a-fA-F]))+$";
            var regex = new Regex(pattern);

            Match match = regex.Match(url);

            Assert.True(match.Success);
            Assert.Equal(url, match.Value);
        }

        // ScenarioId: SCN-31aff03b
        [Fact]
        public void ExtractUrl_BranchFalse_MatchFailsForInvalidUrl()
        {
            // When the input is not a valid URL, match.Success is FALSE
            string notAUrl = "this is not a URL at all!!!";
            string pattern = @"^https?://(?:[a-zA-Z]|[0-9]|[$-_@.&+]|[!*\(\),]|(?:%[0-9a-fA-F][0-9a-fA-F]))+$";
            var regex = new Regex(pattern);

            Match match = regex.Match(notAUrl);

            Assert.False(match.Success);
            // When false, match.Value is empty string
            Assert.Equal(string.Empty, match.Value);
        }

        // ScenarioId: SCN-741d1937
        [Fact]
        public void VerifyEmailAddress_HappyPath_CompletesWithoutException()
        {
            // VerifyEmailAddress uses hardcoded valid email
            var exception = Record.Exception(() => RegularExpressions.VerifyEmailAddress());

            Assert.Null(exception);
            // Verify the email pattern logic
            string email = "edwin.doe@qq.com";
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            var regex = new Regex(pattern);
            bool isValid = regex.IsMatch(email);
            Assert.True(isValid);
        }

        [Fact]
        public void VerifyEmailAddress_ValidEmail_MatchesPattern()
        {
            string email = "test.user+tag@example.org";
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            var regex = new Regex(pattern);

            bool isValid = regex.IsMatch(email);

            Assert.True(isValid);
            Assert.Contains("@", email);
        }

        [Fact]
        public void VerifyEmailAddress_InvalidEmail_DoesNotMatchPattern()
        {
            string email = "not-an-email";
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            var regex = new Regex(pattern);

            bool isValid = regex.IsMatch(email);

            Assert.False(isValid);
            Assert.DoesNotContain("@", email);
        }

        // ScenarioId: SCN-bc803239
        [Fact]
        public void VerifyMobilePhone_HappyPath_CompletesWithoutException()
        {
            // VerifyMobilePhone uses hardcoded valid Chinese mobile number
            var exception = Record.Exception(() => RegularExpressions.VerifyMobilePhone());

            Assert.Null(exception);
            // Verify the mobile pattern logic
            string mobile = "13812345678";
            string pattern = @"^1[3-9]\d{9}$";
            var regex = new Regex(pattern);
            bool isValid = regex.IsMatch(mobile);
            Assert.True(isValid);
        }

        [Fact]
        public void VerifyMobilePhone_ValidMobile_MatchesPattern()
        {
            string mobile = "13812345678";
            string pattern = @"^1[3-9]\d{9}$";
            var regex = new Regex(pattern);

            bool isValid = regex.IsMatch(mobile);

            Assert.True(isValid);
            Assert.Equal(11, mobile.Length);
        }

        [Fact]
        public void VerifyMobilePhone_InvalidMobile_DoesNotMatchPattern()
        {
            string mobile = "12345678901"; // starts with 12, which doesn't match 1[3-9]
            string pattern = @"^1[3-9]\d{9}$";
            var regex = new Regex(pattern);

            bool isValid = regex.IsMatch(mobile);

            Assert.False(isValid);
            Assert.Equal(11, mobile.Length); // length is right but pattern fails
        }

        // ScenarioId: SCN-b9234032
        [Fact]
        public void ReplaceText_HappyPath_CompletesWithoutException()
        {
            // ReplaceText replaces date format from 2024/12/16 to 2024-12-16
            var exception = Record.Exception(() => RegularExpressions.ReplaceText());

            Assert.Null(exception);
            // Verify the replacement logic
            string input = "The date is 2024/12/16.";
            string pattern = @"(\d{4})/(\d{2})/(\d{2})";
            string replacement = "$1-$2-$3";
            var regex = new Regex(pattern);
            string result = regex.Replace(input, replacement);
            Assert.Equal("The date is 2024-12-16.", result);
            Assert.Contains("2024-12-16", result);
        }

        [Fact]
        public void ReplaceText_DateFormatReplacement_CorrectlyTransformsSlashesToDashes()
        {
            string input = "Meeting on 2023/06/15 and 2024/01/30.";
            string pattern = @"(\d{4})/(\d{2})/(\d{2})";
            string replacement = "$1-$2-$3";
            var regex = new Regex(pattern);

            string result = regex.Replace(input, replacement);

            Assert.Equal("Meeting on 2023-06-15 and 2024-01-30.", result);
            Assert.DoesNotContain("/", result.Substring(10)); // no slashes in date part
        }

        // ScenarioId: SCN-56ac5324
        [Fact]
        public void SplitString_HappyPath_CompletesWithoutException()
        {
            // SplitString splits on ; and , characters
            var exception = Record.Exception(() => RegularExpressions.SplitString());

            Assert.Null(exception);
            // Verify the split logic
            string pattern = @"[;,]";
            string input = "apple;banana,orange;grape";
            var regex = new Regex(pattern);
            string[] substrings = regex.Split(input);
            Assert.Equal(4, substrings.Length);
            Assert.Equal("apple", substrings[0]);
        }

        [Fact]
        public void SplitString_InputWithSemicolonAndComma_SplitsIntoFourParts()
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
            string input = "noDividers";
            var regex = new Regex(pattern);

            string[] substrings = regex.Split(input);

            Assert.Single(substrings);
            Assert.Equal("noDividers", substrings[0]);
        }
    }
}
