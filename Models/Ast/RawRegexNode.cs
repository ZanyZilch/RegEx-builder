using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegEx.Models.Ast
{
    // For regex tokens from the palette (\d, \w, ., ^, $, etc.)
    public class RawRegexNode : RegexNode
    {
        public string Text { get; set; }       // contains escaped token
        public bool IsCaseSensitive { get; set; } = true;
        public bool IsCharacterClass { get; set; } = false;
        public RawRegexNode(string text, bool isCharacterClass = false, bool isCaseSensitive = true): base(text)
        {
            Text = text;
            IsCharacterClass = isCharacterClass;
            IsCaseSensitive = isCaseSensitive;
        }

        public override string ToRegex()
        {
            string fullText = Text;

            if (!IsCaseSensitive)
            {
                // Wrap in (?i:...) for case-insensitive match
                return $"(?i:{fullText})";
            }

            return fullText;
        }

    }

}
