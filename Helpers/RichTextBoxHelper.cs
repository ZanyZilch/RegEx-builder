using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace RegEx.Helpers
{
    public static class RichTextBoxHelper
    {
        /// <summary>
        /// Uniform color scheme RichTextBoxHelper uses
        /// </summary>
        private static List<ColorSomethings> colorScheme = new List<ColorSomethings>();

        public class ColorSomethings
        {
            public string Name { get; set; }
            public SolidColorBrush BackgroundColor { get; set; }
            public SolidColorBrush TextColor { get; set; }
        }

        /// <summary>
        /// Builds color schemes used by Regex
        /// </summary>
        public static void InitializeColorScheme()
        {
            colorScheme.Add(new ColorSomethings
            {
                Name = "black",
                BackgroundColor = new SolidColorBrush(Color.FromRgb(0, 0, 0)),
                TextColor = new SolidColorBrush(Color.FromRgb(0, 0, 0))
            });

            colorScheme.Add(new ColorSomethings
            {
                Name = "red",
                BackgroundColor = new SolidColorBrush(Color.FromRgb(212, 159, 159)),
                TextColor = new SolidColorBrush(Color.FromRgb(221, 34, 34))
            });

            colorScheme.Add(new ColorSomethings
            {
                Name = "brown",
                BackgroundColor = new SolidColorBrush(Color.FromRgb(204, 176, 149)),
                TextColor = new SolidColorBrush(Color.FromRgb(136, 68, 0))
            });

            colorScheme.Add(new ColorSomethings
            {
                Name = "purple",
                BackgroundColor = new SolidColorBrush(Color.FromRgb(222, 144, 222)),
                TextColor = new SolidColorBrush(Color.FromRgb(204, 0, 204))
            });

            colorScheme.Add(new ColorSomethings
            {
                Name = "green",
                BackgroundColor = new SolidColorBrush(Color.FromRgb(221, 241, 223)),
                TextColor = new SolidColorBrush(Color.FromRgb(0, 170, 0))
            });

            colorScheme.Add(new ColorSomethings
            {
                Name = "yellow",
                BackgroundColor = new SolidColorBrush(Color.FromRgb(244, 240, 176)),
                TextColor = new SolidColorBrush(Color.FromRgb(221, 119, 0))
            });

            colorScheme.Add(new ColorSomethings
            {
                Name = "blue",
                BackgroundColor = new SolidColorBrush(Color.FromRgb(176, 208, 240)),
                TextColor = new SolidColorBrush(Color.FromRgb(47, 104, 160))
            });

        }

        /// <summary>
        /// Gets all text within the RichTextBox.
        /// </summary>
        /// <param name="rtb">The RichTextBox containing the text to search.</param>
        /// <returns>The plain text content.</returns>
        public static string GetPlainText(this RichTextBox rtb)
        {
            return new TextRange(
                rtb.Document.ContentStart,
                rtb.Document.ContentEnd
            ).Text;
        }


        /// <summary>
        /// Highlights all matches of a regex pattern inside the RichTextBox text.
        /// </summary>
        /// <param name="rtb">The RichTextBox containing the text to search.</param>
        /// <param name="pattern">The regular expression pattern.</param>
        /// <param name="lb">Label used to display regex errors (if any).</param>
        public static void HighlightMatches(this RichTextBox rtb, string pattern, Label lb)
        {
            string text = GetPlainText(rtb);


            // Clear highlights
            var fullRange = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);
            fullRange.ClearAllProperties();

            Regex regex;
            try
            {
                regex = new Regex(pattern);
            }
            catch
            {
                return;
            }

            var matches = regex.Matches(text);
            foreach (Match match in matches)
            {
                TextPointer start = GetTextPointerAtOffset(
                    rtb.Document.ContentStart, match.Index);

                TextPointer end = GetTextPointerAtOffset(
                    rtb.Document.ContentStart, match.Index + match.Length);

                if (start != null && end != null)
                {
                    new TextRange(start, end)
                        .ApplyPropertyValue(TextElement.ForegroundProperty, Brushes.Blue);
                }
            }

            return;
        }


        /// <summary>
        /// Gets a TextPointer at the given character offset starting from this position.
        /// </summary>
        /// <param name="start">The starting TextPointer.</param>
        /// <param name="offset">The amount to offset the position</param>
        /// <returns>TextPointer at the specified offset.</returns>
        public static TextPointer GetTextPointerAtOffset(this TextPointer start, int offset)
        {
            int count = 0;
            TextPointer current = start;

            while (current != null)
            {
                if (current.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string textRun = current.GetTextInRun(LogicalDirection.Forward);
                    if (count + textRun.Length >= offset)
                    {
                        return current.GetPositionAtOffset(offset - count, LogicalDirection.Forward);
                    }
                    count += textRun.Length;
                }

                current = current.GetNextContextPosition(LogicalDirection.Forward);
            }

            return start.DocumentEnd; // fallback
        }


        /// <summary>
        /// Saves the current caret (cursor) position of the RichTextBox.
        /// </summary>
        /// <param name="rtb">The RichTextBox instance.</param>
        /// <returns>The current caret position as an integer.</returns>
        public static int SaveCaretPosition(this RichTextBox rtb)
        {
            TextPointer caret = rtb.CaretPosition;
            return new TextRange(rtb.Document.ContentStart, caret).Text.Length;
        }

        /// <summary>
        /// Sets the caret to a given offset.
        /// </summary>
        /// <param name="rtb">The RichTextBox.</param>
        /// <param name="caretOffset">Offset to restore.</param>
        public static void RestoreCaretPosition(this RichTextBox rtb, int caretOffset)
        {
            TextPointer newCaret = GetTextPointerAtOffset(rtb.Document.ContentStart, caretOffset);
            if (newCaret != null)
            {
                rtb.CaretPosition = newCaret;
            }
        }


        /// <summary>
        /// Replaces all text in the RichTextBox with the given text.
        /// </summary>
        /// <param name="richTextBox">The RichTextBox to update.</param>
        /// <param name="text">The new text.</param>
        public static void SetText(this RichTextBox richTextBox, string text)
        {
            TextRange textRange = new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd);
            textRange.Text = text;
        }


        /// <summary>
        /// Inserts text at the current caret position in the RichTextBox.
        /// </summary>
        /// <param name="rtb">The RichTextBox to update.</param>
        /// <param name="textToAdd">The text to insert.</param>
        public static void AddText(this RichTextBox rtb, string textToAdd)
        {
            if (string.IsNullOrEmpty(textToAdd))
                return;

            int caretOffset = SaveCaretPosition(rtb);
            string currentText = GetPlainText(rtb);

            string newText = currentText.Insert(caretOffset, textToAdd);
            SetText(rtb, newText);

            RestoreCaretPosition(rtb, caretOffset + textToAdd.Length);
        }


        /// <summary>
        /// Inserts text at the current caret position plus an additional offset.
        /// </summary>
        /// <param name="rtb">The RichTextBox to update.</param>
        /// <param name="textToAdd">The text to insert.</param>
        /// <param name="offset">Extra offset to adjust the insertion point.</param>
        public static void AddText(this RichTextBox rtb, string textToAdd, int offset)
        {
            if (string.IsNullOrEmpty(textToAdd))
                return;

            int caretOffset = SaveCaretPosition(rtb);
            string currentText = GetPlainText(rtb);

            string newText = currentText.Insert(caretOffset, textToAdd);
            SetText(rtb, newText);

            RestoreCaretPosition(rtb, caretOffset + textToAdd.Length + offset);
        }


        /// <summary>
        /// Appends text at the end of the RichTextBox
        /// </summary>
        /// <param name="rtb">The RichTextBox to update.</param>
        /// <param name="textToAdd">The text to insert.</param>
        public static void AppendText(this RichTextBox rtb, string textToAdd)
        {
            if (string.IsNullOrEmpty(textToAdd))
                return;

            TextPointer end = rtb.Document.ContentEnd;

            end.InsertTextInRun(textToAdd);

            rtb.CaretPosition = rtb.Document.ContentEnd;
        }


        /// <summary>
        /// Changes the text color of all occurrences of a given string in the RichTextBox.
        /// </summary>
        /// <param name="rtb">The RichTextBox to update.</param>
        /// <param name="textToMark">The text to color.</param>
        /// <param name="color">The color to apply.</param>
        public static void ColorText(this RichTextBox rtb, string textToMark, SolidColorBrush color)
        {
            string fullText = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd).Text;

            if (string.IsNullOrWhiteSpace(textToMark) || !fullText.Contains(textToMark))
            {
                return;
            }

            Regex regex = new Regex(Regex.Escape(textToMark));
            var matches = regex.Matches(fullText);

            foreach (Match match in matches)
            {
                TextPointer start = GetTextPointerAtOffset(rtb.Document.ContentStart, match.Index);
                TextPointer end = GetTextPointerAtOffset(rtb.Document.ContentStart, match.Index + match.Length);
                if (start != null && end != null)
                {
                    new TextRange(start, end).ApplyPropertyValue(TextElement.ForegroundProperty, color);
                }
            }
        }


        /// <summary>
        /// Highlights the background of all occurrences of a given string in the RichTextBox.
        /// </summary>
        /// <param name="rtb">The RichTextBox to update.</param>
        /// <param name="textToMark">The text to highlight.</param>
        /// <param name="color">The background color to apply.</param>
        public static void MarkBackground(this RichTextBox rtb, string textToMark, SolidColorBrush color)
        {
            string fullText = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd).Text;

            if (string.IsNullOrWhiteSpace(textToMark) || !fullText.Contains(textToMark))
            {
                return;
            }

            Regex regex = new Regex(Regex.Escape(textToMark));
            var matches = regex.Matches(fullText);

            foreach (Match match in matches)
            {
                TextPointer start = GetTextPointerAtOffset(rtb.Document.ContentStart, match.Index);
                TextPointer end = GetTextPointerAtOffset(rtb.Document.ContentStart, match.Index + match.Length);
                if (start != null && end != null)
                {
                    new TextRange(start, end).ApplyPropertyValue(TextElement.BackgroundProperty, color);
                }
            }
        }


        /// <summary>
        /// Highlights parts of a regex pattern in the RichTextBox using different colors.
        /// </summary>
        /// <param name="rtb">The RichTextBox to update.</param>
        /// <param name="regexText">The regex pattern to highlight.</param>
        public static void HighlightRegex(this RichTextBox rtb, string regexText)
        {
            // Clear highlights
            var fullRange = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);
            fullRange.ClearAllProperties();

            // Groups & Lookaround
            Regex lookaroundLogicRegex = new Regex(@"\([^\)]*\)|\\1|\(?:[^\)]*\)|\(\?=\S*\)|\(\?!\S*\)");
            foreach (Match match in lookaroundLogicRegex.Matches(regexText))
            {
                var color = colorScheme.FirstOrDefault(c => c.Name == "green");
                ColorText(rtb, match.Value, color.TextColor);

                if (match.Value.StartsWith("(") || match.Value.Contains("(?"))
                {
                    MarkBackground(rtb, match.Value, color.BackgroundColor);
                }
            }

            // Character Classes
            Regex charSetRegex = new Regex(@"(\[[^\]]*\])|(\\[wds\sDWS])|\.");
            foreach (Match match in charSetRegex.Matches(regexText))
            {
                var color = colorScheme.FirstOrDefault(c => c.Name == "yellow");
                ColorText(rtb, match.Value, color.TextColor);

                if (match.Value.StartsWith("["))
                {
                    bool isNegated = match.Value.StartsWith("[^");
                    bool hasContent = match.Value.Length > 3; // [^x]

                    if (isNegated && !hasContent)
                    {
                        MarkBackground(
                            rtb,
                            match.Value,
                            colorScheme.First(c => c.Name == "red").BackgroundColor
                        );
                    }
                    else
                    {
                        MarkBackground(
                            rtb,
                            match.Value,
                            color.BackgroundColor
                        );
                    }
                }

            }

            // Anchors
            Regex anchorRegex = new Regex(@"(?<!\[)(\^|\$|\\b|\\B)");
            foreach (Match match in anchorRegex.Matches(regexText))
            {
                var color = colorScheme.FirstOrDefault(c => c.Name == "brown");
                ColorText(rtb, match.Value, color.TextColor);
            }

            // Quantifiers & Alternations
            Regex metaCharRegex = new Regex(@"(?<!\\)(\+|\*|\?|\{\d+\}|\{\d+,\d+\}|\{\d+,\}|\|)(?![^\(\)]*\))");
            foreach (Match match in metaCharRegex.Matches(regexText))
            {
                var color = colorScheme.FirstOrDefault(c => c.Name == "blue");
                ColorText(rtb, match.Value, color.TextColor);
            }

            // Escaped Characters
            Regex escapedCharRegex = new Regex(@"\\[.*\\]|\\t|\\n|\\r");
            foreach (Match match in escapedCharRegex.Matches(regexText))
            {
                var color = colorScheme.FirstOrDefault(c => c.Name == "purple");
                ColorText(rtb, match.Value, color.TextColor);
            }


        }
    }

}
