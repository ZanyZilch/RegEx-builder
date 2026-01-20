using RegEx.Models.Ast;
using RegEx.Models.Treeview;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace RegEx.Parsing
{
    public class RegexParser
    {
        public enum RegexTokenType
        {
            Literal,
            Escape,
            OpenParen,
            CloseParen,
            CharacterClass,
            Quantifier
        }

        public class RegexToken
        {
            public RegexTokenType Type { get; }
            public string Text { get; }

            public RegexToken(RegexTokenType type, string text)
            {
                Type = type;
                Text = text;
            }
        }
        public List<RegexNode> Parse(string regex)
        {
            var tokenizer = new RegexTokenizer(regex);
            var tokens = tokenizer.Tokenize();

            var builder = new RegexAstBuilder(tokens);
            return builder.Build();
        }
    }

}
