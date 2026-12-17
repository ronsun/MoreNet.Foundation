using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace MoreNet.Foundation.DataAnnotations
{
    /// <summary>
    /// Validates the maximum number of integer digits and fraction digits (decimal places) of a number,
    /// for example <c>[Digits(integerLength: 3, fractionLength: 1)]</c> accepts 123.4 and rejects 123.45.
    /// The sign and trailing zeros (123.40) are not counted.
    /// </summary>
    /// <remarks>
    /// Currently only <see cref="decimal"/> (including <see cref="Nullable{T}"/> of <see cref="decimal"/>) is supported.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public sealed class DigitsAttribute : ValidationAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DigitsAttribute"/> class.
        /// </summary>
        /// <param name="integerLength">The maximum number of digits before the decimal point, from 1 to 28.</param>
        /// <param name="fractionLength">The maximum number of digits after the decimal point, from 0 (integers only) to 28.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="integerLength"/> or <paramref name="fractionLength"/> is out of range.</exception>
        public DigitsAttribute(int integerLength, int fractionLength)
            : base("The {0} field must have at most {1} integer digits and {2} decimal places.")
        {
            if (integerLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(integerLength), "Integer digits must be greater than 0.");
            }

            // 10^29 overflows decimal.
            if (integerLength > 28)
            {
                throw new ArgumentOutOfRangeException(nameof(integerLength), "Integer digits must be less than or equal to 28.");
            }

            if (fractionLength < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fractionLength), "Fraction digits must be greater than or equal to 0.");
            }

            // A decimal has at most 28 decimal places, which is also the limit of decimal.Round.
            if (fractionLength > 28)
            {
                throw new ArgumentOutOfRangeException(nameof(fractionLength), "Fraction digits must be less than or equal to 28.");
            }

            IntegerLength = integerLength;
            FractionLength = fractionLength;
        }

        /// <summary>
        /// Gets the maximum number of digits before the decimal point.
        /// </summary>
        public int IntegerLength { get; }

        /// <summary>
        /// Gets the maximum number of digits after the decimal point.
        /// </summary>
        public int FractionLength { get; }

        /// <inheritdoc/>
        public override string FormatErrorMessage(string name)
        {
            return string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, IntegerLength, FractionLength);
        }

        /// <summary>
        /// Determines whether the value is within both limits.
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <returns>
        /// <c>true</c> if the value is <c>null</c> (leave it to <see cref="RequiredAttribute"/>) or within both limits; otherwise, <c>false</c>.
        /// </returns>
        /// <exception cref="InvalidOperationException">The type of the value is not supported.</exception>
        public override bool IsValid(object value)
        {
            if (value == null)
            {
                return true;
            }

            return value switch
            {
                decimal decimalNumber => IsValidFractionPart(decimalNumber) && IsValidIntegerPart(decimalNumber),
                _ => throw new InvalidOperationException(
                    $"{nameof(DigitsAttribute)} currently supports only decimal values, but the value is of type {value.GetType()}."),
            };
        }

        private bool IsValidIntegerPart(decimal number)
        {
            // At most N integer digits means the absolute value is less than 10^N.
            var integerPartLimit = (decimal)Math.Pow(10, IntegerLength);
            return Math.Abs(number) < integerPartLimit;
        }

        private bool IsValidFractionPart(decimal number)
        {
            // Rounding changes the value only if it has more decimal places than allowed; decimal equality ignores trailing zeros.
            return decimal.Round(number, FractionLength) == number;
        }
    }
}
