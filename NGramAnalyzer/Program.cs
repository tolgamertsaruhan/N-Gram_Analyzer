using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace NGramAnalyzer
{
    class Program
    {
        static void Main(string[] args)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            string[] fileNames = {
                "grimms-fairy-tales_1.txt", "grimms-fairy-tales_2.txt","grimms-fairy-tales_3.txt","grimms-fairy-tales_4.txt",
                "grimms-fairy-tales_5.txt","grimms-fairy-tales_6.txt","grimms-fairy-tales_7.txt"};

            foreach (var fileName in fileNames)
            {
                Console.WriteLine($"Processing file: {fileName}");
                string content;

                try
                {
                    content = File.ReadAllText(fileName, System.Text.Encoding.GetEncoding("ISO-8859-9"));

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error reading file: " + ex.Message);
                    continue;
                }

                content = Regex.Replace(content, @"'\p{L}+", " ");
                List<string> tokens = Regex.Matches(content, @"\p{L}[\p{L}\p{Nd}]*", RegexOptions.Multiline).Cast<Match>().Select(m => m.Value.ToLower()).ToList();

                Stopwatch stopwatch = Stopwatch.StartNew();

                AnalyzeNGrams(tokens, 1);
                AnalyzeNGrams(tokens, 2);
                AnalyzeNGrams(tokens, 3);

                stopwatch.Stop();
                Console.WriteLine($"Runtime: {stopwatch.ElapsedMilliseconds} ms\n");
            }

            Console.WriteLine("Complete.");
        }

        static void AnalyzeNGrams(List<string> tokens, int n)
        {
            Dictionary<string, int> ngramFreq = new Dictionary<string, int>();

            for (int i = 0; i <= tokens.Count - n; i++)
            {
                string ngram = string.Join(" ", tokens.GetRange(i, n));

                if (ngramFreq.ContainsKey(ngram))
                    ngramFreq[ngram]++;
                else
                    ngramFreq[ngram] = 1;
            }

            Console.WriteLine($"Top 10 {n}-grams (Total: {ngramFreq.Count} unique {n}-grams):");

            foreach (var item in ngramFreq.OrderByDescending(kvp => kvp.Value).Take(10))
            {
                Console.WriteLine($"  {item.Key} → {item.Value}");
            }

            Console.WriteLine();
        }
    }
}
