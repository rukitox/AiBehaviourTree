namespace Parsing
{
    class NotNode : ExpressionNode
    {
        #region Fields
        public ExpressionNode Child;
        #endregion
        
        #region Public Methods
        public override bool Evaluate(string sentence)
        {
            return !Child.Evaluate(sentence);
        }
        #endregion
            
    }
}