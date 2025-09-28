using System.IO.Compression;
using System.Security;
using System.Text;
using System.Text.Json;

namespace Labwork_8_part_2
{
    public class Program
    {
        public static void Compressing(string source)
        {
            int ind = source.LastIndexOf(".");
            string compressed = source.Substring(0, ind+1) + "gz";
            FileStream SourceStream = File.OpenRead(source);
            FileStream CompressedStream = File.Create(compressed);
            using (GZipStream Compr = new GZipStream(CompressedStream, CompressionMode.Compress))
            {
                SourceStream .CopyTo(Compr);
            }
        }

        static void Main()
        {
            string dir_path = "D:\\Labwork_7";
            string x = "Our File.txt";
            string h;
            string[] directories = Directory.GetDirectories(dir_path);
            foreach (string dir in directories)
            {
                string[] files = Directory.GetFiles(dir);
                foreach(var file in files)
                {
                    if (Path.GetFileName(file) == x)
                    {
                        h = file;   
                        using (FileStream fstream = File.OpenRead(file))
                        {
                            byte[] buffer = new byte[fstream.Length];
                            fstream.Read(buffer, 0, buffer.Length);
                            string textFromFile = Encoding.UTF8.GetString(buffer);
                            Console.WriteLine(file);
                            Console.WriteLine($"Текст из файла: {textFromFile}");
                            Compressing(h);
                        }
                    }    
                }
            }
            


        }
    }
}