using Blocks.Core;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Submission.Domain.ValueObjects
{
    public class EmailAddress
    {

        public string Value { get; private set; }

        private EmailAddress(string value) => Value = value;

        public static EmailAddress Create(string value) 
        {
            Guard.ThrowIfNullOrWhitespace(value);

            if (!IsValidEmail(value))
                throw new ArgumentException("Invalid EmailFormat");

            return new EmailAddress(value);
        }

        private static bool IsValidEmail(string email)
        {
            // Basic email regex for validation
            const string emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailRegex, RegexOptions.IgnoreCase);
        }

    }
}
