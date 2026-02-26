using UnityEngine;
using UnityEngine.Serialization;

namespace Parsing
{
    [System.Serializable]
    public class ParsingCode
    {
        [TextArea(1,3)]
        public string Pattern;
        public int Priority = 0;
    
        public ParsingCode(string pattern, int priority, string name = null)
        {
            Pattern = pattern;
            Priority = priority;
        }
    }
}
