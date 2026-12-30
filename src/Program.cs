using aden.Tokenizer;
using aden.Token;
using aden.Token.Type;

namespace aden.driver;

public class Driver
{
    public static void Main(string[] args)
    {
        Lexer lexer = new(read_source_content("source.aden"));
        Console.WriteLine("begin tokenizing");  
        lexer.Tokenize();
    }

    private static string read_source_content(string file_name)
    {
        string?f_content = string.Empty;
        string path = $"./aden_source_code/{file_name}";

        Console.WriteLine(File.Exists(path));

        try
        {
            using(StreamReader reader = new($"./aden_source_code/{file_name}"))
            {
                f_content = reader.ReadToEnd();
            }
        }
        
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }

        return f_content;
    }
}