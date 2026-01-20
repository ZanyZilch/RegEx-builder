using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Media;

namespace RegEx.Helpers
{
    public static class RegexHelper
    {

        public static RegexOptions Options { get; set; } = RegexOptions.None;
        //private static readonly HashSet<char> RegexSpecialChars = new()
        //{
        //    '.', '^', '$', '*', '+', '?', '(', ')', '[', ']', '{', '}', '|', '\\'
        //};

        //public static bool IsSpecialRegexChar(char c)
        //{
        //    return RegexSpecialChars.Contains(c);
        //}


        public static void UpdateRegexValidationUI(this RichTextBox rtb, bool isValid)
        {
            if (isValid)
            {
                rtb.Background = Brushes.White;          // normal
                rtb.BorderBrush = Brushes.Gray;          // normal border
            }
            else
            {
                rtb.Background = new SolidColorBrush(Color.FromRgb(255, 200, 200)); // light red
                rtb.BorderBrush = Brushes.Red;
            }
        }


        public static bool IsValidRegex(string pattern, Label lb)
        {
            if (string.IsNullOrWhiteSpace(pattern)) return false;

            try
            {
                Regex.Match("", pattern, Options);
                return true;
            }
            catch (ArgumentException ex)
            {
                string msg = ex.Message;
                lb.Content = "Invalid regex: " + msg.Remove(0, pattern.Length + 4);
                Console.WriteLine("Invalid regex: " + msg);
                return false;
            }
        }

        public static bool IsValidRegex(string pattern)
        {
            if (string.IsNullOrWhiteSpace(pattern)) return false;

            try
            {
                Regex.Match("", pattern, Options);
                return true;
            }
            catch (ArgumentException ex)
            {
                string msg = ex.Message;
                Console.WriteLine("Invalid regex: " + msg);
                return false;
            }
        }

        public static string GetExplanation(string pattern)
        {
            StringBuilder explanation = new StringBuilder();

            if (string.IsNullOrWhiteSpace(pattern))
            {
                return "No regex entered.";
            }

            int groupCount = 0;
            int setCount = 0;

            for (int i = 0; i < pattern.Length; i++)
            {
                char ch = pattern[i];

                switch (ch)
                {
                    // Character sets
                    case '[':
                        setCount++;
                        explanation.AppendLine("[ Character set.  Match any character in the set.");
                        break;
                    case ']':
                        if (setCount > 0)
                        {
                            setCount--;
                        }
                        explanation.AppendLine("] Character set. Closes a character set.");
                        break;

                    case '^':
                        if (i > 0 && pattern[i - 1] == '[')
                        {
                            explanation.AppendLine("[^ Negated set. Match any character that is not in the set.");
                        }
                        else
                        {
                            explanation.AppendLine("Anchor: '^' matches the start of the string.");
                        }
                        break;

                    case '.':
                        explanation.AppendLine("Character: '.' matches any single character except newline.");
                        break;
                    case '$':
                        explanation.AppendLine("Anchor: '$' matches the end of the string.");
                        break;

                    // Escape sequences
                    case '\\':
                        if (i + 1 < pattern.Length)
                        {
                            char nextChar = pattern[i + 1];
                            switch (nextChar)
                            {
                                case 'd':
                                    explanation.AppendLine("Character Class: '\\d' matches any digit (0-9).");
                                    break;
                                case 'D':
                                    explanation.AppendLine("Character Class: '\\D' matches any non-digit.");
                                    break;
                                case 'w':
                                    explanation.AppendLine("Character Class: '\\w' matches any word character (letters, digits, underscore).");
                                    break;
                                case 'W':
                                    explanation.AppendLine("Character Class: '\\W' matches any non-word character.");
                                    break;
                                case 's':
                                    explanation.AppendLine("Character Class: '\\s' matches any whitespace character (space, tab, newline, etc.).");
                                    break;
                                case 'S':
                                    explanation.AppendLine("Character Class: '\\S' matches any non-whitespace character.");
                                    break;
                                default:
                                    explanation.AppendLine($"Escape character '\\{nextChar}' is unrecognized or invalid.");
                                    break;
                            }
                            i++;
                        }
                        break;

                    // Quantifiers
                    case '*':
                        explanation.AppendLine("Quantifier: '*' matches 0 or more occurrences of the previous character or group.");
                        break;
                    case '+':
                        explanation.AppendLine("Quantifier: '+' matches 1 or more occurrences of the previous character or group.");
                        break;
                    case '?':
                        explanation.AppendLine("Quantifier: '?' matches 0 or 1 occurrence of the previous character or group.");
                        break;
                    case '{':
                        explanation.AppendLine("Quantifier: '{n,m}' matches between n and m occurrences of the previous character or group.");
                        break;

                    // Alternation
                    case '|':
                        explanation.AppendLine("| Alternation. Acts like a boolean OR. Matches the expression before or after the |.");
                        break;

                    // Groups
                    case '(':
                        groupCount++;
                        explanation.AppendLine("Group: '(' starts a capturing group.");
                        break;
                    case ')':
                        if (groupCount > 0)
                        {
                            groupCount--;
                        }
                        explanation.AppendLine("Group: ')' ends a capturing group.");
                        break;

                    default:
                        explanation.AppendLine($"{ch}: Character  Matches the '{ch}' character (char code {Convert.ToInt32(ch)}). Case sensitive.");
                        break;
                }
            }

            if (groupCount > 0)
            {
                explanation.AppendLine("Error: Unmatched opening parentheses '('.");
            }
            if (setCount > 0)
            {
                explanation.AppendLine("Error: Unmatched opening square bracket '['.");
            }

            return explanation.ToString();
        }

    }
}


