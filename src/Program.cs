using aden.Tokenizer;
using aden.TokenObject;
using aden.Token_Type;
using System.Diagnostics;

namespace aden.driver;

public class Driver
{
    public static void Main(string[] args)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();
        Lexer lexer = new(read_source_content("source.aden"));
        Console.WriteLine("begin tokenizing");  

        List<Token> tokens = (List<Token>)lexer.Tokenize();

        foreach(var item in tokens)
        {
            Console.WriteLine(item);
        }
        stopwatch.Stop();
        Console.WriteLine($"[{stopwatch.ElapsedMilliseconds} ms]");
    }

    private static string read_source_content(string file_name)
    {
        string? f_content = string.Empty;

        try
        {
            using(StreamReader reader = new($"./aden_source_code/{file_name}"))
            {
                f_content = reader.ReadToEnd();
            }
        }
        
        catch(Exception e)
        {
            Console.WriteLine("Resolving Source Error : " + e.Message);
        }

        return f_content;
    }
    // private static void print_to_file(string file_name,)
    // {
    //     using(StreamWriter writer = new($"./src/{file_name}"))
    //     {
    //         writer.()
    //     }
    // }
}