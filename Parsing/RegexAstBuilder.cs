using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RegEx.Models.Ast;
using static RegEx.Parsing.RegexParser;

namespace RegEx.Models.Treeview
{
    public class RegexAstBuilder
    {
        private readonly List<RegexToken> _tokens;
        private int _index;

        public RegexAstBuilder(List<RegexToken> tokens)
        {
            _tokens = tokens;
        }

        public List<RegexNode> Build()
        {
            return ParseNodes();
        }

        private List<RegexNode> ParseNodes()
        {
            var nodes = new List<RegexNode>();
            RawRegexNode lastLeaf = null;

            while (_index < _tokens.Count)
            {
                var token = _tokens[_index];

                switch (token.Type)
                {
                    case RegexTokenType.Quantifier:
                    case RegexTokenType.Literal:
                    case RegexTokenType.Escape:
                        lastLeaf = new RawRegexNode(token.Text);
                        nodes.Add(lastLeaf);
                        break;

                    case RegexTokenType.CharacterClass:
                        nodes.Add(new GroupNode(
                            GroupType.CharacterClass,
                            token.Text
                        ));
                        lastLeaf = null;
                        break;

                    case RegexTokenType.OpenParen:
                        _index++;
                        var children = ParseNodes();
                        var groupText = string.Concat(children.Select(c => c.ToRegex()));
                        var group = new GroupNode(GroupType.Capturing, groupText);
                        foreach (var child in children)
                            group.Children.Add(child);
                        nodes.Add(group);
                        lastLeaf = null;
                        break;

                    case RegexTokenType.CloseParen:
                        return nodes;
                }

                _index++;
            }

            return nodes;
        }
    }

}
