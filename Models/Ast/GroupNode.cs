using System;
using System.Collections.Generic;
using System.Linq;

namespace RegEx.Models.Ast
{
    public enum GroupType
    {
        Capturing,
        NonCapturing,
        PositiveLookahead,
        NegativeLookahead,
        CharacterClass // for [abc] and [^abc]
    }

    public class GroupNode : RegexNode
    {
        public GroupType Type { get; }
        public string Text { get; set; }

        public GroupNode(GroupType type, string text): base(GetDisplayName(type, text))
        {
            Type = type;
            Text = text;
        }

        public override bool CanHaveChildren
        {
            get { return Type != GroupType.CharacterClass; }
        }

        public override string ToRegex()
        {
            if (Type == GroupType.CharacterClass)
                return Text; // e.g., [^\s]

            string content = string.Concat(Children.Select(c => c.ToRegex()));

            switch (Type)
            {
                case GroupType.Capturing:
                    return "(" + content + ")";
                case GroupType.NonCapturing:
                    return "(?:" + content + ")";
                case GroupType.PositiveLookahead:
                    return "(?=" + content + ")";
                case GroupType.NegativeLookahead:
                    return "(?!" + content + ")";
                default:
                    return content;
            }
        }

        public void RefreshDisplayName()
        {
            // recompute display name based on children
            string literal = string.Concat(Children.Select(c => c.ToRegex()));
            base.DisplayName = GetDisplayName(Type, literal);
        }

        private static string GetDisplayName(GroupType type, string literal)
        {
            switch (type)
            {
                case GroupType.Capturing:
                    return "(" + literal + ") Capturing Group";
                case GroupType.NonCapturing:
                    return "(?:" + literal + ") Non-Capturing Group";
                case GroupType.PositiveLookahead:
                    return "(?=" + literal + ") Positive Lookahead";
                case GroupType.NegativeLookahead:
                    return "(?!" + literal + ") Negative Lookahead";
                case GroupType.CharacterClass:
                    return "[" + literal + "] Character Class";
                default:
                    return literal;
            }
        }
    }
}
