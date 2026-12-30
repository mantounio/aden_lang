using System;
using aden.Token_Type;
using aden.TokenObject;

namespace aden.Tokenizer;

public class Lexer(string source)
{
    private string _source = source;
    private List<Token> tokens {get;set;} = new();
    
    private int start = 0;
    private int pos = 0;
    private int line = 1;

    public IEnumerable<Token> Tokenize()
    {
        while(pos < _source.Count())
        {
            start = pos;
            char_to_Token();
        }
        tokens.Add(new Token(TokenType.EOF,null,null,line));
        
        return tokens;
    }

    private void char_to_Token()
    {
        char c = _source[pos++];
        switch (c)
        {
            // single characters to Tokens
            case '+' : add_token(TokenType.PLUS);break;
            case '-' : add_token(TokenType.MINUS);break;
            case '*' : add_token(TokenType.STAR);break;
            case '(' : add_token(TokenType.LEFT_PAREN);break;
            case ')' : add_token(TokenType.RIGHT_PAREN);break;
            case '{' : add_token(TokenType.LEFT_BRACE);break;
            case '}' : add_token(TokenType.RIGHT_BRACE);break;
            case '[' : add_token(TokenType.LEFT_BRACKET);break;
            case ']' : add_token(TokenType.RIGHT_BRACKET);break;

            // omitting whitespace characters
            case ' ':
            case '\t':
            case '\r':
                break;
            case '\n':
                line++;
                break;
        }
    }

    private void add_token(TokenType type,object value)
    {
       string lexeme = _source[start .. pos];

       tokens.Add(new Token(type,lexeme,value,line));
    }
    private void add_token(TokenType type) => add_token(type,null);
}