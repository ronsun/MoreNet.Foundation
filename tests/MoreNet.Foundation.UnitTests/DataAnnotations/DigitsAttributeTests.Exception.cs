using FluentAssertions;
using NUnit.Framework;
using System;

namespace MoreNet.Foundation.DataAnnotations.Tests
{
    [TestFixture()]
    public partial class DigitsAttributeTests
    {
        [Test()]
        // integerLength: below min, above max
        [TestCase(0, 0, "integerLength")]
        [TestCase(29, 0, "integerLength")]
        // fractionLength: below min, above max
        [TestCase(3, -1, "fractionLength")]
        [TestCase(3, 29, "fractionLength")]
        public void ConstructorTest_OutOfRange_ThrowExpectedException(int stubIntegerLength, int stubFractionLength, string expectedParameterName)
        {
            // arrange

            // act
            Action action = () => _ = new DigitsAttribute(stubIntegerLength, stubFractionLength);

            // assert
            action.Should().ThrowExactly<ArgumentOutOfRangeException>().WithParameterName(expectedParameterName);
        }

        [Test()]
        public void IsValidTest_UnsupportedType_ThrowExpectedException()
        {
            // arrange
            var target = new DigitsAttribute(3, 2);

            // act
            Action action = () => target.IsValid(123);

            // assert
            action.Should().ThrowExactly<InvalidOperationException>();
        }
    }
}
