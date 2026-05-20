using System.Collections.Generic;
using System.IO;

namespace LabRegex
{
    public static class FileReader
    {
        public static IEnumerable<string> ReadWords(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(filePath);
            }
            return File.ReadLines(filePath);
        }
    }
}