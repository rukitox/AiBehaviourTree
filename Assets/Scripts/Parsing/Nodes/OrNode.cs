using System.Collections.Generic;
using System.Linq;

namespace Parsing
{
    class OrNode : ExpressionNode
    {
        #region Fields
        public readonly List<ExpressionNode> Children = new();
        #endregion
        
        #region Public Methods
        public override bool Evaluate(string sentence)
        {
            return Children.Any(c => c.Evaluate(sentence));
        }
        #endregion
            
    }
}