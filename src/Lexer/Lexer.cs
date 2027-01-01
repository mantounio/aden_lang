using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

    public Dictionary<string,TokenType> keywords{get;} = new()
    {
        {"var",TokenType.VAR},
        {"const",TokenType.CONST},
        {"write",TokenType.WRITE},
        {"if",TokenType.IF},
        {"else",TokenType.ELSE},
        {"for",TokenType.FOR},
        {"while",TokenType.WHILE}
    };

    public IEnumerable<Token> Tokenize()
    {
        while(pos < _source.Count())
        {
            start = pos;
            char_to_Token();
        }
        tokens.Add(new Token(TokenType.EOF,null!,null!,line));
        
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
            case ',' : add_token(TokenType.COMMA);break;
            case ':' : add_token(TokenType.COLON);break;
            case ';' : add_token(TokenType.SEMI_COLON);break;
            case '.' : add_token(TokenType.DOT);break;

            // double character to Tokens:
            case '>' : add_token(next_is('=') ? TokenType.GREATER_EQUAL : TokenType.GREATER);break;
            case '<' : add_token(next_is('=') ? TokenType.LESS_EQUAL : TokenType.LESS);break;
            case '=' : add_token(next_is('=') ? TokenType.EQUAL_EQUAL : TokenType.EQUAL);break;
            case '!' : add_token(next_is('=') ? TokenType.BANG_EQUAL : TokenType.BANG);break;
            
            case '"':
                String_Token();
                break;

            case '/':
                if (next_is('/'))
                {
                    while(peek() != '\n')
                    {
                        if(peek() == '\n')
                        {
                            line++;
                        }
                        pos++;
                    }
                }
                else add_token(TokenType.DIV);break;
                

            // omitting whitespace characters
            case ' ':
            case '\t':
            case '\r':
                break;
            case '\n':
                line++;
                break;

            default:
                if (is_digit(c)) Number_Token();
                else if (is_alphabet(c)) Identifier_Or_Keyword_Token();
                break;
                
        }
    }

    private void add_token(TokenType type,object value)
    {
       string lexeme = _source[start .. pos];

       tokens.Add(new Token(type,lexeme,value,line));
    }
    private void add_token(TokenType type) => add_token(type,null!);

    private char peek()
    {
        if(pos >= _source.Count()) return '\0';
        return _source[pos];
    }
    public bool next_is(char c)
    {
        if(peek() == c)
        {
            pos++;
            return true;
        }

        return false;
    }

    private void String_Token() // FIX : ADD UNTERMINATED STRINGS and FIX PEEK FOR STRING_TOKEN()
    {
        while(peek() != '"')
        {
            if(peek() == '\n')
            {
                line++;
            }
            pos++;
        }

        pos++;

        if(peek() != '"')
        {
            Console.WriteLine("Error : unterminated string");
        }

        object str_val = _source[(start + 1) .. (pos - 1)];
        add_token(TokenType.STRING,str_val);
    }
    
    private bool is_digit(char c) => c >= '0' && c <= '9';

    private void Number_Token()
    {   

        while (is_digit(peek()))
        {
            pos++;
        }

        object number_val = Convert.ToInt32(_source[start .. pos]);
        add_token(TokenType.NUMBER,number_val);
    }
    private bool is_alphabet(char c)
    {
        return c >= 'a' && c <= 'z' ||
               c >= 'A' && c <= 'Z' ||
               c == '_';
    }

    private void Identifier_Or_Keyword_Token()
    {
        while(is_alphabet(peek()) || is_digit(peek()))
        {
            pos++;
        }

        string val = _source[start .. pos];

        if(keywords.TryGetValue(val,out TokenType value)) // if true it means it found a keyword otherwise means
                                                          //                            it found a identifier
            add_token(value,val);
        else add_token(TokenType.Identifier,val);    
    }
    
}