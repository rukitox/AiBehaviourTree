namespace Parsing
{
    // ABSTRACT EXPRESSION TREE ROOT
    public abstract class ExpressionNode
    {
        public abstract bool Evaluate(string sentence);
    }

}

