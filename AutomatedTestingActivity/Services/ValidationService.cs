using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace AutomatedTestingActivity.Services
{
    public class ValidationService : IValidationService
    {
        public bool IsPasswordStrong(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            // Minimum length 8
            if (password.Length < 8)
                return false;

            // Contains a number
            if (!Regex.IsMatch(password, @"\d"))
                return false;

            // Contains uppercase
            if (!Regex.IsMatch(password, @"[A-Z]"))
                return false;

            return true;
        }
    }

}
