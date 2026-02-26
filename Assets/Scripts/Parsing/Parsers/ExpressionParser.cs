using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Parsing
{
    public class ExpressionParser
    {
        #region Fields
        private readonly List<string> _tokens;
        private int _pos;
        #endregion
        
        #region Constructors
        public ExpressionParser(string input)
        {
            _tokens = Tokenize(input);
            _pos = 0;
        }
        #endregion

        #region Public Methods

        public ExpressionNode ParseExpression()
        {
            // OR has lowest precedence
            return ParseOr();
        }
        #endregion

        #region Private Methods
        // This method handles OR
        private ExpressionNode ParseOr()
        {
            var node = ParseAnd();
            while (Match("|"))
            {
                var orNode = new OrNode();
                orNode.Children.Add(node);
                orNode.Children.Add(ParseAnd());
                node = orNode;
            }
            return node;
        }
        
        // This method handles AND
        private ExpressionNode ParseAnd()
        {
            var node = ParseUnary();
            while (PeekIsTerm())
            {
                var andNode = new AndNode();
                andNode.Children.Add(node);
                andNode.Children.Add(ParseUnary());
                node = andNode;
            }
            return node;
        }

        // This method handles NOT and GROUPING
        private ExpressionNode ParseUnary()
        {
            if (Match("!"))
            {
                return new NotNode { Child = ParseUnary() };
            }
            
            if (Match("("))
            {
                var inner = ParseExpression();
                Expect(")");
                return inner;
            }

            return new WordNode(Next());
        }
        
        #region Helpers
        private bool PeekIsTerm()
        {
            if (_pos >= _tokens.Count)
            {
                return false;
            }
            string t = _tokens[_pos];
            
            return t != ")" && t != "|";
        }

        private bool Match(string expected)
        {
            if (_pos < _tokens.Count && _tokens[_pos] == expected)
            {
                _pos++;
                return true;
            }
            return false;
        }

        private void Expect(string expected)
        {
            if (!Match(expected))
            {
                throw new Exception($"Expected '{expected}' at position {_pos}");
            }
        }

        private string Next()
        {
            if (_pos >= _tokens.Count)
            {
                throw new Exception("Unexpected end of expression");
            }
            return _tokens[_pos++];
        }

        private List<string> Tokenize(string input)
        {
            var tokens = new List<string>();
            var regex = new Regex(@"\s*(\(|\)|\||!|&[^\s()|!]+)\s*");

            foreach (Match m in regex.Matches(input))
            {
                tokens.Add(m.Groups[1].Value);
            }
            return tokens;
        }
        #endregion
        #endregion
    }
}