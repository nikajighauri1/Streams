namespace Streams_nj
{
    class StreamHelper
    {
        public static void CopyToTxt(string inPath, string outPath)
        {
            int count = 0;
            try
            {
                StreamReader reader = new(inPath);
                StreamWriter writer = new(outPath);
                while (!reader.EndOfStream)
                {
                    count++;
                    string line = reader.ReadLine()!;
                    writer.WriteLine($"{count}. {line}");
                }
                reader.Close();
                writer.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Error type: {ex.GetType}");
            }

        }

        public static int SumOfNumbers(string inPath)
        {
            int sum = 0;
            try
            {
                StreamReader reader = new(inPath);
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine()!;
                    sum += int.Parse(line);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Error type: {ex.GetType}");
            }
            return sum;
        }

        public static void SymbolCount(string inPath)
        {
            try
            {
                Dictionary<char, int> symbols = new();
                StreamReader reader = new(inPath);

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();

                    foreach (char x in line)
                    {
                        if (symbols.ContainsKey(x))
                        {
                            symbols[x]++;
                        }
                        else
                        {
                            symbols[x] = 1;
                        }
                    }
                }

                reader.Close();

                foreach (var a in symbols)
                {
                    Console.WriteLine($"{a.Key} - {a.Value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Error type: {ex.GetType}");
            }

        }

        public static void WordCount(string inPath)
        {
            try
            {
                Dictionary<string, int> wordsCount = new();
                StreamReader reader = new(inPath);

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] words = line.Split(' ');

                    foreach (string word in words)
                    {
                        if (word == "")
                            continue;
                        if (wordsCount.ContainsKey(word))
                        {
                            wordsCount[word]++;
                        }
                        else
                        {
                            wordsCount[word] = 1;
                        }

                    }
                }
                reader.Close();

                foreach (var a in wordsCount)
                {
                    Console.WriteLine($"{a.Key} - {a.Value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Error type: {ex.GetType}");
            }
        }
    }
}
