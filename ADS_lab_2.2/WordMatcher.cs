using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace LabRegex
{
    public static class WordMatcher
    {
        private static readonly string Pattern = @"^0[0-9]*![0-9]*1$";

        public static IEnumerable<string> FindMatches(IEnumerable<string> words)
        {
            Regex regex = new Regex(Pattern);
            List<string> matches = new List<string>();

            foreach (var word in words)
            {
                if (regex.IsMatch(word))
                {
                    matches.Add(word);
                }
            }

            return matches;
        }
    }
}