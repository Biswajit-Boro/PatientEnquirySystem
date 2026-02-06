using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text.RegularExpressions;

namespace PatientEnquirySystem
{
    public static class PatientIdValidator
    {
        private static readonly Regex Pattern =
            new Regex("^[A-Z0-9]{3}\\d{4}/\\d{6}$");

        public static bool IsValid(string value)
        {
            return !string.IsNullOrWhiteSpace(value)
                   && Pattern.IsMatch(value);
        }
    }
}