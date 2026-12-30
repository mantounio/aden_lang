using System;
using aden.Token_Type;
using aden.TokenObject;

namespace aden.Tokenizer;

public class Lexer(string source)
{
    private string _source = source;
    public List<Token> tokens {get;set;} = new();
    
    private int start = 0;
    private int pos = 0;
    private int line = 1;

    public void Tokenize()
    {
        while(pos < _source.Count())
        {
            char c = _source[pos];
            char_to_Token(c);
            
            pos++;
        }
    }

    private void char_to_Token(char c)
    {
        switch (c)
        {
            case '+' : add_token(TokenType.PLUS);break;
            case '-' : add_token(TokenType.MINUS);break;
            default :  add_token(TokenType.EOF);break;
        }
    }

    private void add_token(TokenType type)
    {
        tokens.Add(new Token(type,null,null,line));
    }
}