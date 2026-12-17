using FluentAssertions;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MoreNet.Foundation.DataAnnotations.Tests
{
    [TestFixture()]
    public partial class DigitsAttributeTests
    {
        [Test()]
        // both min
        [TestCase(1, 0)]
        // both max
        [TestCase(28, 28)]
        public void ConstructorTest(int stubIntegerLength, int stubFractionLength)
        {
            // arrange

            // act
            var actual = new DigitsAttribute(stubIntegerLength, stubFractionLength);

            // assert
            actual.IntegerLength.Should().Be(stubIntegerLength);
            actual.FractionLength.Should().Be(stubFractionLength);
        }

        [Test()]
        [TestCaseSource(nameof(IsValidTest_WithinLimits_ReturnTrue_TestCases))]
        public void IsValidTest_WithinLimits_ReturnTrue(int stubIntegerLength, int stubFractionLength, decimal stubValue)
        {
            // arrange
            var target = new DigitsAttribute(stubIntegerLength, stubFractionLength);

            // act
            var actual = target.IsValid(stubValue);

            // assert
            actual.Should().BeTrue();
        }

        public static IEnumerable IsValidTest_WithinLimits_ReturnTrue_TestCases()
        {
            // both parts exactly at the limit, and the sign is not counted
            yield return new TestCaseData(3, 2, -999.99m);

            // trailing zeros are not counted
            yield return new TestCaseData(3, 1, 123.400m);

            // the largest integer limit
            yield return new TestCaseData(28, 0, 9999999999999999999999999999m);
        }

        [Test()]
        [TestCaseSource(nameof(IsValidTest_ExceedsLimits_ReturnFalse_TestCases))]
        public void IsValidTest_ExceedsLimits_ReturnFalse(int stubIntegerLength, int stubFractionLength, decimal stubValue)
        {
            // arrange
            var target = new DigitsAttribute(stubIntegerLength, stubFractionLength);

            // act
            var actual = target.IsValid(stubValue);

            // assert
            actual.Should().BeFalse();
        }

        public static IEnumerable IsValidTest_ExceedsLimits_ReturnFalse_TestCases()
        {
            // one integer digit too many, also for a negative value
            yield return new TestCaseData(3, 2, -1000m);

            // one decimal place too many
            yield return new TestCaseData(3, 2, 0.001m);

            // just above the largest integer limit
            yield return new TestCaseData(28, 0, 10000000000000000000000000000m);
        }

        [Test()]
        public void IsValidTest_Null_ReturnTrue()
        {
            // arrange
            var target = new DigitsAttribute(3, 2);

            // act
            var actual = target.IsValid(null);

            // assert
            actual.Should().BeTrue();
        }

        [Test()]
        public void FormatErrorMessageTest_ErrorMessageResource()
        {
            // arrange
            var target = new DigitsAttribute(3, 2)
            {
                ErrorMessageResourceType = typeof(StubResources),
                ErrorMessageResourceName = nameof(StubResources.DigitsMessage),
            };

            // act
            var actual = target.FormatErrorMessage("Price");

            // assert
            actual.Should().Be("Resource Price: 3/2");
        }

        [Test()]
        public void IsValidTest_ModelValidation_NullableDecimal_ReturnErrorMessageAndMemberName()
        {
            // arrange
            var stubModel = new StubModel { Price = 1.234m };
            var results = new List<ValidationResult>();

            // act
            var actual = Validator.TryValidateObject(stubModel, new ValidationContext(stubModel), results, true);

            // assert
            actual.Should().BeFalse();
            results.Should().ContainSingle();
            results[0].ErrorMessage.Should().Be("The Price field must have at most 3 integer digits and 2 decimal places.");
            results[0].MemberNames.Should().Equal(nameof(StubModel.Price));
        }

        public static class StubResources
        {
            public static string DigitsMessage
            {
                get
                {
                    return "Resource {0}: {1}/{2}";
                }
            }
        }

        private class StubModel
        {
            [Digits(integerLength: 3, fractionLength: 2)]
            public decimal? Price { get; set; }
        }
    }
}
