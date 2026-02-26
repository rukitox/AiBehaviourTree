using System;
using System.Collections.Generic;

namespace Parsing
{
    // PUBLIC API
    public static class SentenceParser
    {
        /// <summary>
        /// Main entry: checks every pattern and find the best match for the sentence
        /// </summary>
        public static ParsingCode FindBestMatch(string sentence, List<ParsingCode> codes)
        {
            ParsingCode best = null;

            foreach (var code in codes)
            {
                if (Matches(sentence, code.Pattern))
                {
                    if (best == null || code.Priority > best.Priority)
                    {
                        best = code;
                    }
                }
            }

            return best;
        }
        
        /// <summary>
        /// Checks whether a sentence matches a parsing code
        /// </summary>
        private static bool Matches(string sentence, string pattern)
        {
            if (string.IsNullOrWhiteSpace(pattern))
            {
                return false;
            }

            try
            {
                var parser = new ExpressionParser(pattern);
                ExpressionNode root = parser.ParseExpression();
                return root.Evaluate(sentence);
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError($"Parsing error: {e.Message}");
                return false;
            }
        }
    }
}