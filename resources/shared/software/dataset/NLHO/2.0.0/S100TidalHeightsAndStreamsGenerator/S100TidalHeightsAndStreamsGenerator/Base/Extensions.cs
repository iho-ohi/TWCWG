using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace S100TidalHeightsAndStreamsGenerator.Base
{
    public static class Extensions
    {
        #region Generic extension methods

        /// <summary>
        ///     Checks if one or more of the given items is present in item.
        /// </summary>
        /// <typeparam name="T">which type</typeparam>
        /// <param name="item">T type of item to execute method on</param>
        /// <param name="items">items to look for</param>
        /// <returns></returns>
        public static bool In<T>(this T item, params T[] items)
        {
            if (items == null)
                throw new ArgumentNullException("items");

            return items.Contains(item);
        }

        #endregion

        #region int extension methods

        /// <summary>
        /// 
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public static string ShortMonthName(this int i)
        {
            var dateTime = new DateTime(2022, i, 1);
            return dateTime.ToString("MMM", new CultureInfo("en-US")).Replace(".", "").ToUpper();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public static string FullMonthName(this int i)
        {
            var dateTime = new DateTime(2022, i, 1);
            return dateTime.ToString("MMMM");
        }

        #endregion

        #region String extension methods 

        /// <summary>
        ///     Checks if the string begins with the supplied substring
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <param name="beginString">substring</param>
        /// <returns></returns>
        public static bool BeginsWith(this string item, string beginString)
        {
            if (String.IsNullOrEmpty(item) || String.IsNullOrEmpty(beginString) || item.Length < beginString.Length)
            {
                return false;
            }

            return item.Substring(0, beginString.Length).Equals(beginString);
        }

        /// <summary>
        ///     Returns EN or NL language code based on the input string
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <returns>EN or NL</returns>
        public static string IsWhichLanguage(this string item)
        {
            return item.ContainsWords(true, false, "the", "be", "are", "and", "or", "to", "north", "south", "netherlands", "germany", "german", "belgium", "chart", "maritime", "routeing", "streams", "sea", "lake", "river") ? "eng" : "nld";
        }

        /// <summary>
        ///     Capitalizes the string
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static string Capitalize(this string item)
        {
            if (String.IsNullOrEmpty(item))
            {
                return item;
            }

            return char.ToUpper(item.First()) + item.Substring(1).ToLower();
        }

        /// <summary>
        ///     Converts input string to camel case
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <returns>camelCase version of the string</returns>
        public static string ToCamelCase(this string item)
        {
            if (!string.IsNullOrEmpty(item) && item.Length > 1)
            {
                return Char.ToLowerInvariant(item[0]) + item.Substring(1);
            }
            return item;
        }

        /// <summary>
        ///     Returns the string before a given character (divider)
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <param name="divider">character to use as end of string part</param>
        /// <param name="includeDivider">include divider in the returned string</param>
        /// <returns></returns>
        public static string StringBefore(this string item, string divider, bool includeDivider = true)
        {
            if (String.IsNullOrEmpty(item))
            {
                return "";
            }

            if (!item.Contains(divider))
            {
                return item;
            }

            return item.Substring(0, item.IndexOf(divider) + (includeDivider ? 1 : 0));
        }

        /// <summary>
        ///     Returns the string after a given character (divider)
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <param name="divider">character to use as end of string part</param>
        /// <returns></returns>
        public static string StringAfter(this string item, string divider)
        {
            if (String.IsNullOrEmpty(item))
            {
                return "";
            }

            if (!item.Contains(divider))
            {
                return "";
            }

            return item.LastPart(divider); ;
        }

        /// <summary>
        ///      Checks if one or more of the given item strings are contained in the target item
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <param name="ignoreCase">true if the case can be ignored</param>
        /// <param name="items">array of items used in the match</param>
        /// <returns>True if one of the list of string items is contained inside the specified string</returns>
        public static bool Contains(this string item, bool ignoreCase = false, params string[] items)
        {
            if (items == null)
                throw new ArgumentNullException("items");

            foreach (string value in items)
            {
                if (ignoreCase)
                {
                    if (item.ToUpper().Contains(value.ToUpper()))
                    {
                        return true;
                    }
                }
                else
                {
                    if (item.Contains(value))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        ///      Checks if one or more of the given item strings are contained as a word in the target string
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <param name="ignoreCase">true if the case can be ignored</param>
        /// <param name="matchAllWords">true if all words be matched</param>
        /// <param name="items">array of items used in the match</param>
        /// <returns>True if one of the list of string items is contained inside the specified string</returns>
        public static bool ContainsWords(this string item, bool ignoreCase = false, bool matchAllWords = false, params string[] items)
        {
            if (items == null)
                throw new ArgumentNullException("items");

            string[] tokenizedItemString = item.Split(new[] { " ", "," }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string value in tokenizedItemString)
            {
                if (ignoreCase)
                {
                    if (matchAllWords == false)
                    {
                        if (items.ToList().Exists(p => p.ToUpper().Equals(value.ToUpper())))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (items.ToList().Exists(p => p.ToUpper().Equals(value.ToUpper())) == false)
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    if (matchAllWords == false)
                    {
                        if (items.ToList().Exists(p => p.Equals(value)))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (items.ToList().Exists(p => p.Equals(value)) == false)
                        {
                            return false;
                        }
                    }
                }
            }

            return matchAllWords ? true : false;
        }

        /// <summary>
        ///     Returns the day name of a given index
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <returns></returns>
        public static string DayName(this int index)
        {
            string[] dayNames = { "", "monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday" };

            if (index < 0 || index > dayNames.Length)
            {
                return "";
            }

            return dayNames[index];
        }

        /// <summary>
        ///     Returns the index of the given day name
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <returns>index of the given day-name</returns>
        public static int DayNumber(this string item)
        {
            if (String.IsNullOrEmpty(item))
            {
                return -1;
            }

            string[] dayNames = { "", "monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday" };

            var index = dayNames.ToList().FindIndex(i => i.Trim().ToLower().Equals(item.Trim().ToLower()));
            return index;
        }

        /// <summary>
        /// Returns a new string in which all occurrences of a specified string in the current instance are replaced with another 
        /// specified string according the type of search to use for the specified string.
        /// </summary>
        /// <param name="str">The string performing the replace method.</param>
        /// <param name="oldValue">The string to be replaced.</param>
        /// <param name="newValue">The string replace all occurrences of <paramref name="oldValue"/>. 
        /// If value is equal to <c>null</c>, than all occurrences of <paramref name="oldValue"/> will be removed from the <paramref name="str"/>.</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search.</param>
        /// <returns>A string that is equivalent to the current string except that all instances of <paramref name="oldValue"/> are replaced with <paramref name="newValue"/>. 
        /// If <paramref name="oldValue"/> is not found in the current instance, the method returns the current instance unchanged.</returns>
        [DebuggerStepThrough]
        public static string Replace(this string str,
            string oldValue, string newValue,
            StringComparison comparisonType)
        {

            // Check inputs.
            if (str == null)
            {
                // Same as original .NET C# string.Replace behavior.
                throw new ArgumentNullException(nameof(str));
            }
            if (oldValue == null)
            {
                // Same as original .NET C# string.Replace behavior.
                throw new ArgumentNullException(nameof(oldValue));
            }
            if (oldValue.Length == 0)
            {
                // Same as original .NET C# string.Replace behavior.
                throw new ArgumentException("String cannot be of zero length.");
            }
            if (str.Length == 0)
            {
                // Same as original .NET C# string.Replace behavior.
                return str;
            }


            //if (oldValue.Equals(newValue, comparisonType))
            //{
            //This condition has no sense
            //It will prevent method from replacesing: "Example", "ExAmPlE", "EXAMPLE" to "example"
            //return str;
            //}



            // Prepare string builder for storing the processed string.
            // Note: StringBuilder has a better performance than String by 30-40%.
            StringBuilder resultStringBuilder = new StringBuilder(str.Length);



            // Analyze the replacement: replace or remove.
            bool isReplacementNullOrEmpty = string.IsNullOrEmpty(newValue);



            // Replace all values.
            const int valueNotFound = -1;
            int foundAt;
            int startSearchFromIndex = 0;
            while ((foundAt = str.IndexOf(oldValue, startSearchFromIndex, comparisonType)) != valueNotFound)
            {

                // Append all characters until the found replacement.
                int charsUntilReplacment = foundAt - startSearchFromIndex;
                bool isNothingToAppend = charsUntilReplacment == 0;
                if (!isNothingToAppend)
                {
                    resultStringBuilder.Append(str, startSearchFromIndex, charsUntilReplacment);
                }



                // Process the replacement.
                if (!isReplacementNullOrEmpty)
                {
                    resultStringBuilder.Append(newValue);
                }


                // Prepare start index for the next search.
                // This needed to prevent infinite loop, otherwise method always start search 
                // from the start of the string. For example: if an oldValue == "EXAMPLE", newValue == "example"
                // and comparisonType == "any ignore case" will conquer to replacing:
                // "EXAMPLE" to "example" to "example" to "example" … infinite loop.
                startSearchFromIndex = foundAt + oldValue.Length;
                if (startSearchFromIndex == str.Length)
                {
                    // It is end of the input string: no more space for the next search.
                    // The input string ends with a value that has already been replaced. 
                    // Therefore, the string builder with the result is complete and no further action is required.
                    return resultStringBuilder.ToString();
                }
            }


            // Append the last part to the result.
            int charsUntilStringEnd = str.Length - startSearchFromIndex;
            resultStringBuilder.Append(str, startSearchFromIndex, charsUntilStringEnd);


            return resultStringBuilder.ToString();

        }
        
        /// <summary>
        ///     Assumes given string is a (partial) timestring and converts it to a valid xs:time string
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <returns>Valid xs:time string</returns>
        public static string ToXsTime(this string item)
        {
            if (!String.IsNullOrEmpty(item) && item.Length > 1)
            {
                var splittedItems = new List<string>();
                if (item.IsNumeric())
                {
                    if (item.Length == 2)
                    {
                        item = $"0{item.First()}0{item.Last()}";
                    }
                    else if (item.Length == 3 || item.Length == 5)
                    {
                        item = $"0{item}";
                    }

                    var regex = new Regex("([0-9]{2})([0-9]{2})([0-9]{0,2})");

                    if (regex.IsMatch(item))
                    {
                        Match match = regex.Match(item);
                        for (int i = 1; i < match.Groups.Count; i++)
                        {
                            if (short.TryParse(match.Groups[i].Value, out short numValue))
                            {
                                splittedItems.Add(numValue.ToString("00"));
                            }
                        }
                    }
                }
                else
                {
                    splittedItems = item.RegexSplit();
                }

                if (splittedItems.Count == 2)
                {
                    splittedItems.Add("00");
                }

                foreach (var splittedItem in splittedItems)
                {
                    if (!splittedItem.IsNumeric())
                    {
                        return "";
                    }
                }

                return splittedItems.Join(":");
            }

            return "";
        }

        /// <summary>
        ///     Assumes given string is a (partial) datetime string and converts it to a valid xs:dateTime string
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <returns>Valid xs:datetime string</returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string ToXsDateTime(this string item)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static DateTime ToDateTime(this string item)
        {
            if (DateTime.TryParse(item, CultureInfo.InvariantCulture, out DateTime parsedDate))
            {
                return parsedDate;
            }
            else
            {
                if (DateTime.TryParseExact(item, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                if (DateTime.TryParseExact(item, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date1))
                {
                    return date1;
                }

                if (DateTime.TryParseExact(item, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date2))
                {
                    return date2;
                }

                if (DateTime.TryParseExact(item, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date3))
                {
                    return date3;
                }

                if (DateTime.TryParseExact(item, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date4))
                {
                    return date4;
                }

                if (DateTime.TryParseExact(item, "yyyy-MM-ddTHH:mmZ", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date5))
                {
                    return date5;
                }

                if (DateTime.TryParseExact(item, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date6))
                {
                    return date6;
                }

                if (DateTime.TryParseExact(item, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date7))
                {
                    return date7;
                }
            }

            return DateTime.MinValue;
        }

        /// <summary>
        ///     Returns true if the string contains a numerical value
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <returns></returns>
        public static bool IsNumeric(this string item)
        {
            return (int.TryParse(item, out _) || double.TryParse(item, out _));
        }

        /// <summary>
        ///     Returns part after specified start character
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <param name="startFrom">start from specified character</param>
        /// <returns>New string</returns>
        public static string LastPart(this string item, char startFrom)
        {
            var start = item.LastIndexOf(startFrom);
            if (start <= 0)
            {
                return item;
            }

            return item.Substring(start + 1, item.Length - start - 1);
        }

        /// <summary>
        ///     Returns part after specified start character
        /// </summary>
        /// <param name="item">string to execute method on</param>
        /// <param name="startFrom">start from specified character</param>
        /// <returns>New string</returns>
        public static string LastPart(this string item, string startFrom)
        {
            if (string.IsNullOrEmpty(item))
            {
                throw new ArgumentException($"'{nameof(item)}' cannot be null or empty.", nameof(item));
            }

            if (string.IsNullOrEmpty(startFrom) || startFrom.Length != 1)
            {
                throw new ArgumentException($"'{nameof(startFrom)}' cannot be null or empty.", nameof(startFrom));
            }

            var start = item.LastIndexOf(char.Parse(startFrom));
            if (start <= 0)
            {
                return item;
            }

            return item.Substring(start + 1, item.Length - start - 1);
        }

        /// <summary>
        ///     Cut length characters off of the left part of the string
        /// </summary>
        /// <param name="item">extension string</param>
        /// <param name="length">number of characters to cut off</param>
        /// <returns>New string</returns>
        public static string StripLeft(this string item, int length)
        {
            if (item.Length - length < 0)
            {
                return item;
            }

            return item.Substring(length, item.Length - length);
        }

        /// <summary>
        ///     Cut length characters off of the right part of the string
        /// </summary>
        /// <param name="item">extension string</param>
        /// <param name="length">number of characters to cut off</param>
        /// <returns>New string</returns>
        public static string StripRight(this string item, int length)
        {
            if (item.Length - length < 0)
            {
                return item;
            }

            return item.Substring(0, item.Length - length);
        }

        /// <summary>
        /// Converts string to float
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static float ToFloat(this string item)
        {
            if (!float.TryParse(item, out float convertedValue))
            {
                float.TryParse(item.Replace(".", ","), out convertedValue);
            }

            return convertedValue;
        }

        /// <summary>
        /// Converts string to double
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static double ToDouble(this string item)
        {
            if (!double.TryParse(item, out double convertedValue))
            {
                double.TryParse(item.Replace(".", ","), out convertedValue);
            }

            return convertedValue;
        }

        /// <summary>
        /// Converts string to number
        /// </summary>
        /// <param name="item">string</param>
        /// <returns>int value</returns>
        public static int ToNumber(this string item)
        {
            if (int.TryParse(item, out int value))
            {
                return value;
            }

            return -1;
        }

        /// <summary>
        ///     Split the given string based on a variable split token. Initially it tries to split on 
        ///     the comma separator. If that fails it tries to see what the split token can be by using 
        ///     a regex. It deletes all alphanumerical characters and sees what is left behind. That is
        ///     used as the split token (separation character).
        /// </summary>
        /// <param name="item"></param>
        /// <returns>Splitted string</returns>
        public static List<string> RegexSplit(this string item)
        {
            var splittedList = new List<string>();
            if (!String.IsNullOrEmpty(item))
            {
                if (item.Contains(","))
                {
                    splittedList.AddRange(item.Split(new[] { ',' }));
                }
                else
                {
                    var regex = new Regex("[a-zA-Z0-9$]*");
                    var replacedNotAllowedAcronyms = regex.Replace(item, "");
                    if (replacedNotAllowedAcronyms.Length > 0)
                    {
                        var separationCharacter = replacedNotAllowedAcronyms[0];
                        splittedList.AddRange(item.Split(separationCharacter));
                    }
                }
            }

            return splittedList;
        }

        /// <summary>
        ///     Recombines the given string based on a given separation character. Default it tries 
        ///     to join on the comma as separation character.
        /// </summary>
        /// <param name="item">String containing multiple items separated by a specific character</param>
        /// <param name="separationString">New separation STRING used to recombine the stringitems</param>
        /// <returns></returns>
        public static string Recombine(this string item, string separationString = ",")
        {
            var splittedList = item.RegexSplit();

            var recombinedString = "";
            if (splittedList.Count > 0)
            {
                foreach (var acronym in splittedList)
                {
                    recombinedString += $"{(separationString.Length > 1 ? separationString[0].ToString() : "")}{acronym}{separationString}";
                }
                recombinedString = recombinedString.Substring(0, recombinedString.Length - 1);
            }

            return recombinedString;
        }

        #endregion

        #region List extension methods

        /// <summary>
        ///    Clone implementation for lists 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <returns></returns>
        public static List<T> Clone<T>(this List<T> items) where T : ICloneable
        {
            return items.Select(item => (T)item.Clone()).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items"></param>
        /// <returns></returns>
        public static int Count<T>(this List<T> items)
        {
            var count = 0;
            foreach (T item in items)
            {
                count++;
            }
            return count;
        }

        /// <summary>
        ///     Limits the amount of listitems to the specified count
        /// </summary>
        /// <param name="item">List</param>
        /// <param name="itemAmount">Amount of items to limit to</param>
        /// <returns>Resulting list</returns>
        public static List<T> LimitTo<T>(this List<T> item, int itemAmount)
        {
            if (item == null)
            {
                return new List<T>();
            }

            if (item.Count > itemAmount)
            {
                item.RemoveRange(itemAmount, item.Count - itemAmount);
            }

            return item;
        }

        /// <summary>
        ///     Adds the unique values of given enumerable to a given list
        /// </summary>
        /// <param name="items"></param>
        public static void AddRangeUnique(this List<string> items, IEnumerable<string> itemsToAdd)
        {
            items.AddRange(itemsToAdd);
            _ = items.Distinct().ToList();
        }

        /// <summary>
        ///     Joins a list of strings to a string separated by the specified delimeter
        /// </summary>
        /// <param name="items">list of strings to join</param>
        /// <param name="delimiter">delimiter. No delimiter means comma</param>
        /// <returns>joined string</returns>
        public static string Join(this List<string> items, string delimiter = ",")
        {
            if (items == null)
                return "";

            return String.Join<string>(delimiter, items);
        }

        #endregion

        #region Dictionary extension methods

        /// <summary>
        ///     Adds a dictionary to a dictionary and overwrites the data present in the first dictionary
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dic"></param>
        /// <param name="dicToAdd"></param>
        public static void AddRangeOverride<TKey, TValue>(this IDictionary<TKey, TValue> dic, IDictionary<TKey, TValue> dicToAdd)
        {
            dicToAdd.ForEach(x => dic[x.Key] = x.Value);
        }

        /// <summary>
        ///     Adds a dictionary to a dictionary but only adds new non existent values
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dic"></param>
        /// <param name="dicToAdd"></param>
        public static void AddRangeNewOnly<TKey, TValue>(this IDictionary<TKey, TValue> dic, IDictionary<TKey, TValue> dicToAdd)
        {
            dicToAdd.ForEach(x => { if (!dic.ContainsKey(x.Key)) dic.Add(x.Key, x.Value); });
        }

        /// <summary>
        ///     
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dic"></param>
        /// <param name="dicToAdd"></param>
        public static void AddRange<TKey, TValue>(this IDictionary<TKey, TValue> dic, IDictionary<TKey, TValue> dicToAdd)
        {
            dicToAdd.ForEach(x => dic.Add(x.Key, x.Value));
        }

        /// <summary>
        ///     Checks if a key is present in the dictionary
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dic"></param>
        /// <param name="keys"></param>
        /// <returns></returns>
        public static bool ContainsKey<TKey, TValue>(this IDictionary<TKey, TValue> dic, IEnumerable<TKey> keys)
        {
            bool result = false;
            keys.ForEachOrBreak((x) => { result = dic.ContainsKey(x); return result; });
            return result;
        }

        #endregion

        #region Array methods

        /// <summary>
        ///     Method checks if the specified 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public static int Inside<T>(this T[] array, T[] source)
        {
            if (array == null || source == null) return -1;
            if (array.Length == 0) return -1;
            if (source.Length == 0) return -1;
            if (source.Length > array.Length) return -1;

            int i = 0;
            while (!array[i].Equals(source[0]) && ++i < array.Length) ;

            if (i >= array.Length) return -1;

            if (array[i + source.Length - 1].Equals(source[^1]))
            {
                return i;
            }

            return -1;
        }

        #endregion

        #region Double extensions

        public static double Sum(this double[,] values)
        {
            double sum = 0;
            foreach (var value in values)
            {
                sum += value;
            }

            return sum;
        }

        #endregion

        #region IEnumerable extension methods

        /// <summary>
        ///     Executes an action over each enumerated source item. Source item type can be given.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="action"></param>
        public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
        {
            foreach (var item in source)
                action(item);
        }

        /// <summary>
        ///     Executes an action over each enumerated source item but bails out if the 
        ///     function returns an error (returns false) upon execution.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="func"></param>
        public static void ForEachOrBreak<T>(this IEnumerable<T> source, Func<T, bool> func)
        {
            foreach (var item in source)
            {
                bool result = func(item);
                if (result) break;
            }
        }

        /// <summary>
        ///     Dispose all option for each enumerable
        /// </summary>
        /// <param name="set"></param>
        public static void DisposeAll(this IEnumerable set)
        {
            foreach (Object obj in set)
            {
                var disp = obj as IDisposable;
                if (disp != null)
                {
                    disp.Dispose();
                }
            }
        }

        #endregion
    }
}