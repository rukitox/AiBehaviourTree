using System.Text.RegularExpressions;

namespace Parsing
{
    public static class WordMatcher
    {
        public static bool MatchesWord(string sentence, string pattern)
        {
            // Remove leading &
            string core = pattern.TrimStart('&');

            // Replace [a/b/c] or [s] appropriately
            string regex = Regex.Replace(core, @"\[([^\]]+)\]", match =>
            {
                string inner = match.Groups[1].Value.Trim();

                if (inner.Contains("/"))
                {
                    // Multiple explicit options: [y/ies] → (y|ies)
                    string[] options = inner.Split('/');
                    return "(?:" + string.Join("|", options) + ")";
                }
                else
                {
                    // Single text: make it optional
                    return "(?:" + Regex.Escape(inner) + ")?";
                }
            });

            // Escape all other regex special characters except our alternatives
            // We'll escape everything except ( ) | ? : 
            regex = Regex.Replace(regex, @"[\\^$.+*?{}[\]]", m =>
            {
                // keep (, ), |, ? : as-is
                if (m.Value == "(" || m.Value == ")" || m.Value == "|" || m.Value == "?" || m.Value == ":")
                {
                    return m.Value;
                }
                return "\\" + m.Value;
            });

            // Add word boundaries
            regex = $@"\b{regex}\b";
            return Regex.IsMatch(sentence, regex, RegexOptions.IgnoreCase);
        }
    }
}