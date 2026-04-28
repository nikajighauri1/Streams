using System.IO;

namespace Streams_nj
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\input.txt";
            string outputPath = @"D:\output.txt";

            //Console.WriteLine("Please insert text file location");
            //string path = $@"{Console.ReadLine()}";
            //Console.Clear();

            if (path == null || outputPath == null)
                throw new ArgumentNullException(nameof(path));

            //Console.WriteLine($"Sum: {StreamHelper.SumOfNumbers(path)}");
            StreamHelper.CopyToTxt(path, outputPath);
            StreamHelper.SymbolCount(path);
            Console.WriteLine();
            StreamHelper.WordCount(path);
        }
    }
}
