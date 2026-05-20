using System;
using System.IO;

namespace LabRegex
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string filePath = "input.txt";
            CreateDummyFile(filePath);

            try
            {
                var words = FileReader.ReadWords(filePath);
                var matchedWords = WordMatcher.FindMatches(words);

                Console.WriteLine("Слова, що відповідають заданому синтаксису:");

                foreach (var word in matchedWords)
                {
                    Console.WriteLine(word);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadLine();
        }

        static void CreateDummyFile(string path)
        {
            if (!File.Exists(path))
            {
                string[] sampleWords =
                {
                    "0123!4561",
                    "0!1",
                    "099!881",
                    "123!456",
                    "0abc!1231",
                    "012!345",
                    "000!111",
                    "0!9991",
                    "01234561",
                    "00!01"
                };
                File.WriteAllLines(path, sampleWords);
            }
        }
    }
}