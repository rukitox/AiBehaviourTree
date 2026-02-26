using UnityEngine;
using System.Collections.Generic;

namespace Parsing
{
    [CreateAssetMenu(fileName = "ParsingDatabase", menuName = "Parsing/Parsing Database")]
    public class ParsingDatabase : ScriptableObject
    {
        public List<ParsingCode> Codes = new List<ParsingCode>();
    }
}
