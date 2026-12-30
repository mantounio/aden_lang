using System;
using aden.Token.Type;
using aden.Token;

namespace aden.Tokenizer;

public class Lexer(string source)
{
    private string _source = source;
    
    private int start = 0;
    private int pos = 0;
    private int line = 1;

    public void Tokenize()
    {
        
        char curr = _source[pos];

        Console.WriteLine(curr);

        pos++;
    }
}