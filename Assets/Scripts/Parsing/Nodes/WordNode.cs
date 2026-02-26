namespace Parsing
{
    class WordNode : ExpressionNode
    {
        #region Fields
        private readonly string _pattern;
        #endregion

        #region Constructor
        public WordNode(string pattern)
        {
            _pattern = pattern;
        }
        #endregion
        
        #region Public Methods
        public override bool Evaluate(string sentence)
        {
            return WordMatcher.MatchesWord(sentence, _pattern);
        }
        #endregion
    }
}