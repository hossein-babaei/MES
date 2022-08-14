using System;
using System.Collections.Generic;

namespace MES.Application.Library.Extensions
{
    public static class StringExtension
    {
        /// <summary>
        /// A tool for recognizing numbers in a string
        /// </summary>
        /// <param name="str">Text for recognition</param>
        /// <returns>returns true if all characters of input string are number</returns>
        public static bool IsNumber(this string str)
        {
            Dictionary<char, char> NumbersDictionary = new Dictionary<char, char>
            {
                ['0'] = '0',
                ['1'] = '1',
                ['2'] = '2',
                ['3'] = '3',
                ['4'] = '4',
                ['5'] = '5',
                ['6'] = '6',
                ['7'] = '7',
                ['8'] = '8',
                ['9'] = '9'
            };
            bool result = true;
            foreach (var item in str)
            {
                if (!NumbersDictionary.ContainsKey(item))
                {
                    result = false;
                }
            }
            return result;
        }

        /// <summary>
        /// Convert english numbers to persian numbers
        /// </summary>
        /// <param name="englishStr">string that contains English numbers</param>
        /// <returns>string that contains Persian numbers</returns>
        public static string EnglishToPersian(this string englishStr)
        {
            Dictionary<char, char> LettersDictionary = new Dictionary<char, char>
            {
                ['0'] = '۰',
                ['1'] = '۱',
                ['2'] = '۲',
                ['3'] = '۳',
                ['4'] = '۴',
                ['5'] = '۵',
                ['6'] = '۶',
                ['7'] = '۷',
                ['8'] = '۸',
                ['9'] = '۹'
            };
            foreach (var item in englishStr)
            {
                if (LettersDictionary.ContainsKey(item))
                {
                    englishStr = englishStr.Replace(item, LettersDictionary[item]);
                }
            }
            return englishStr;
        }

        /// <summary>
        /// Convert persian numbers to english numbers
        /// </summary>
        /// <param name="persianStr">string that contains Persian numbers</param>
        /// <returns>string that contains English numbers</returns>
        public static string PersianToEnglish(this string persianStr)
        {
            Dictionary<char, char> LettersDictionary = new Dictionary<char, char>
            {
                ['ك'] = 'ک',
                ['د'] = 'د',
                ['ب'] = 'ب',
                ['ز'] = 'ز',
                ['ذ'] = 'ذ',
                ['ش'] = 'ش',
                ['س'] = 'س',
                ['ى'] = 'ی',
                ['ي'] = 'ی',
                ['۰'] = '0',
                ['۱'] = '1',
                ['۲'] = '2',
                ['۳'] = '3',
                ['۴'] = '4',
                ['۵'] = '5',
                ['۶'] = '6',
                ['۷'] = '7',
                ['۸'] = '8',
                ['۹'] = '9'
            };
            foreach (var item in persianStr)
            {
                if (LettersDictionary.ContainsKey(item))
                {
                    persianStr = persianStr.Replace(item, LettersDictionary[item]);
                }
            }
            return persianStr;
        }
        public static string ArabicToPersian(this string arabicStr)
        {
            Dictionary<char, char> LettersDictionary = new Dictionary<char, char>
            {
                ['ك'] = 'ک',
                ['د'] = 'د',
                ['ب'] = 'ب',
                ['ز'] = 'ز',
                ['ذ'] = 'ذ',
                ['ش'] = 'ش',
                ['س'] = 'س',
                ['ى'] = 'ی',
                ['ي'] = 'ی',
                ['١'] = '۱',
                ['٢'] = '۲',
                ['٣'] = '۳',
                ['٤'] = '۴',
                ['٥'] = '۵',
                ['٦'] = '۶',
                ['٧'] = '۷',
                ['٨'] = '۸',
                ['٩'] = '۹',
                ['٠'] = '۰'
            };
            foreach (var item in arabicStr)
            {
                if (LettersDictionary.ContainsKey(item))
                {
                    arabicStr = arabicStr.Replace(item, LettersDictionary[item]);
                }
            }
            return arabicStr;
        }

        public static DateTime StringToDateTime(this string str)
        {
            if (str is null)
                return new DateTime();

            var splittedDatetime = str.Split("/");

            if (splittedDatetime.Length == 1)
                return DateTime.Parse(str);

            var date = DateTime.Parse($"{splittedDatetime[0]}/{splittedDatetime[1]}/{splittedDatetime[2]}");
            return new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second);
        }
    }
}