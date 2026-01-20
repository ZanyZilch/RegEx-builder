using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static RegEx.Parsing.RegexParser;

namespace RegEx.Parsing
{
    class RegexTokenizer
    {
        private readonly string _input;
        private int _index;

        public RegexTokenizer(string input)
        {
            _input = input;
        }

        public List<RegexToken> Tokenize()
        {
            var tokens = new List<RegexToken>();

            while (_index < _input.Length)
            {
                char c = _input[_index];

                if (c == '\\')
                {
                    tokens.Add(new RegexToken(
                        RegexTokenType.Escape,
                        _input.Substring(_index, 2)
                    ));
                    _index += 2;
                }
                else if (c == '(')
                {
                    tokens.Add(new RegexToken(RegexTokenType.OpenParen, "("));
                    _index++;
                }
                else if (c == ')')
                {
                    tokens.Add(new RegexToken(RegexTokenType.CloseParen, ")"));
                    _index++;
                }
                else if (c == '[')
                {
                    int start = _index++;
                    while (_index < _input.Length && _input[_index] != ']')
                    {
                        if (_input[_index] == '\\') _index++;
                        _index++;
                    }
                    _index++; // include ]
                    tokens.Add(new RegexToken(
                        RegexTokenType.CharacterClass,
                        _input.Substring(start, _index - start)
                    ));
                }
                else if ("*+?{".Contains(c))
                {
                    int start = _index++;
                    if (c == '{')
                    {
                        while (_index < _input.Length && _input[_index] != '}')
                            _index++;
                        _index++;
                    }
                    tokens.Add(new RegexToken(
                        RegexTokenType.Quantifier,
                        _input.Substring(start, _index - start)
                    ));
                }
                else
                {
                    int start = _index;
                    while (_index < _input.Length &&
                           !"\\()[]*+?{".Contains(_input[_index]))
                    {
                        _index++;
                    }

                    tokens.Add(new RegexToken(
                        RegexTokenType.Literal,
                        _input.Substring(start, _index - start)
                    ));
                }
            }

            return tokens;
        }
    }

}
