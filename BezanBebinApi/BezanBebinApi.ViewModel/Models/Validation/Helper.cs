using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace BezanBebinApi.ViewModel.Models.Validation;

public static class Helpers
{
    public static string RelatedCaseNoNormalJsonFix(this string data)
    {
        var temp = "";
        temp = data.Replace(@"\", string.Empty);
        temp = temp.Replace("\"{", "{");
        temp = temp.Replace("}\"", "}");
        temp = temp.Replace("\n", "");
        temp = temp.Replace("\n", "");
        temp = temp.Replace("\r", "");
        temp = temp.Replace("{\"", "{'");
        temp = temp.Replace("\":", "':");
        temp = temp.Replace(",\"", ",'");
        temp = temp.Replace(":\"", ":'");
        temp = temp.Replace("\",", "',");
        temp = temp.Replace("\"}", "'}");
        temp = temp.Replace("\"{", "{");
        temp = temp.Replace("}\"", "}");
        return temp;
    }

    public static bool IsValidPostCode(this string value)
    {
        if (string.IsNullOrEmpty(value)) return false;

        var postalCodePatterns = new Dictionary<string, string>
        {
            { "AF", @"^\d{4}$" }, // Afghanistan
            { "AX", @"^\d{5}$|^[A-Z]{2}-\d{5}$" }, // Åland Islands
            { "AL", @"^\d{4}$" }, // Albania
            { "DZ", @"^\d{5}$" }, // Algeria
            { "AS", @"^\d{5}$|^\d{5}-\d{4}$" }, // American Samoa
            { "AD", @"^[A-Z]{2}\d{3}$" }, // Andorra
            { "AI", @"^AI-2640$" }, // Anguilla
            { "AR", @"^\d{4}$|^[A-Z]\d{4}[A-Z]{3}$" }, // Argentina
            { "AU", @"^\d{4}$" }, // Australia
            { "AT", @"^\d{4}$" }, // Austria
            { "BD", @"^\d{4}$" }, // Bangladesh
            { "BE", @"^\d{4}$" }, // Belgium
            { "BR", @"^\d{5}-\d{3}$" }, // Brazil
            { "CA", @"^[A-Z]\d[A-Z] \d[A-Z]\d$" }, // Canada
            { "CN", @"^\d{6}$" }, // China
            { "DK", @"^\d{4}$" }, // Denmark
            { "FR", @"^\d{5}$" }, // France
            { "DE", @"^\d{5}$" }, // Germany
            { "IN", @"^\d{6}$" }, // India
            { "ID", @"^\d{5}$" }, // Indonesia
            { "IT", @"^\d{5}$" }, // Italy
            { "JP", @"^\d{3}-\d{4}$" }, // Japan
            { "MX", @"^\d{5}$" }, // Mexico
            { "NL", @"^\d{4} [A-Z]{2}$" }, // Netherlands
            { "NZ", @"^\d{4}$" }, // New Zealand
            { "NO", @"^\d{4}$" }, // Norway
            { "PK", @"^\d{5}$" }, // Pakistan
            { "PH", @"^\d{4}$" }, // Philippines
            { "PL", @"^\d{2}-\d{3}$" }, // Poland
            { "PT", @"^\d{4}-\d{3}$" }, // Portugal
            { "RU", @"^\d{6}$" }, // Russia
            { "ZA", @"^\d{4}$" }, // South Africa
            { "ES", @"^\d{5}$" }, // Spain
            { "SE", @"^\d{5}$" }, // Sweden
            { "CH", @"^\d{4}$" }, // Switzerland
            { "TR", @"^\d{5}$" }, // Turkey
            { "GB", @"^([Gg][Ii][Rr] 0[Aa]{2})|((([A-Za-z][0-9]{1,2})|(([A-Za-z][A-Ha-hJ-Yj-y][0-9]{1,2})|(([A-Za-z][0-9][A-Za-z])|([A-Za-z][A-Ha-hJ-Yj-y][0-9]?[A-Za-z]))))\s?[0-9][A-Za-z]{2})$" }, // United Kingdom
            { "US", @"^\d{5}$|^\d{5}-\d{4}$" }, // United States
            { "VN", @"^\d{5}$" } // Vietnam
        };

        foreach (var item in postalCodePatterns)
        {
            bool isValid = Regex.IsMatch(value, item.Value, RegexOptions.IgnoreCase);
            if (isValid)
            {
                return true;
            }
        }

        return false;
    }

    public static bool IsValidUserName(this string value)
    {
        if (string.IsNullOrEmpty(value)) return true;
        if (string.IsNullOrEmpty(value) || value == "string" ) return false;

        string pattern = @"^[a-zA-Z0-9]+$";
        Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
        return regex.IsMatch(value);
    }


    public static bool IsValidPhoneNumber(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return false;

        //string pattern = @"^\+?\d{0,3}[\s.-]?\(?\d{3}\)?[\s.-]?\d{3}[\s.-]?\d{4}$";
        string pattern = @"^09[0-9]{9}$";
        Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
        return regex.IsMatch(input);
    }

    public static bool IsValidEmail(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return true;

        string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
        Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
        return regex.IsMatch(input);
    }

    public static bool IsNumber(this string input)
    {
        if (string.IsNullOrEmpty(input)) return false;

        var match = Regex.Match(input, @"^\d+$", RegexOptions.IgnoreCase);
        if (match.Success) return true;

        return false;
    }

    public static bool IsNumber(this string input, int Count)
    {
        if (string.IsNullOrEmpty(input)) return false;

        var match = Regex.Match(input, @"^\d+{" + Count.ToString() + @"}$", RegexOptions.IgnoreCase);
        if (match.Success) return true;

        return false;
    }

    public static string PhoneNumberNormal(this string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        return input.Replace("-", "").Replace(" ", "").Replace("(", "").Replace(")", ""); ;
    }

    public static string FixContentToken(this string var)
    {
        return var.Replace("\"", "").Replace("\\u0022", "\"");
    }

    public static string RemoveQuotation(this string var)
    {
        return var.Replace("\"", "");
    }
}